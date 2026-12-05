/* =====================================================================
   Migration 001_core_identity  (FINAL)
   Run on a database built from the baseline database/schema.sql.

   What it does
     1. Patients : detail columns become NULLable, new is_Temporary column
     2. Patients : CHECK  - permanent patients must be complete
     3. Patients : SEQUENCE for new IDs (imported IDs 100..1599 are kept,
                   the sequence starts above the maximum, i.e. 1600)
     4. AppUser  : doct_Id / nurse_Id links, CHECK, one-login-per-person indexes
     5. SchemaMigration bookkeeping table

   Design (so it can be re-run safely)
     * Everything runs inside ONE transaction: it either completes or changes nothing.
     * Every step checks first and prints [done] or [skip]. Running it twice is harmless.
     * All DDL is dynamic SQL, so nothing is compiled against objects that may not
       exist yet or already exist.
     * Pre-flight checks run BEFORE any change and stop with a clear message:
         - AppUser holds Doctor/Nurse accounts that cannot be linked automatically
         - Patients holds incomplete rows or invalid gender values
       No patient data or ID is ever modified.

   After any data import run:   EXEC dbo.usp_ResyncPatientSequence;
   Typical order on a fresh machine:  schema.sql -> load_data.py -> this migration
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;
GO
USE HMERS;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @sql NVARCHAR(MAX), @n INT, @m NVARCHAR(1000), @ck SYSNAME;

BEGIN TRY
    /* ---------------- 0. Pre-flight checks (change nothing) ---------------- */
    IF COL_LENGTH('dbo.AppUser', 'doct_Id') IS NULL
       AND EXISTS (SELECT 1 FROM dbo.AppUser WHERE role IN ('Doctor', 'Nurse'))
    BEGIN
        SELECT @n = COUNT(*) FROM dbo.AppUser WHERE role IN ('Doctor', 'Nurse');
        SET @m = CONCAT('Migration 001 stopped, nothing was changed: dbo.AppUser has ', @n,
            ' Doctor/Nurse account(s) that are not linked to a staff record, and they cannot be linked automatically. ',
            'Delete them (DELETE FROM dbo.AppUser WHERE role IN (''Doctor'',''Nurse'')) and re-create them through the API, then run this script again.');
        THROW 50001, @m, 1;
    END

    IF COL_LENGTH('dbo.Patients', 'is_Temporary') IS NULL
    BEGIN
        SELECT @n = COUNT(*) FROM dbo.Patients
        WHERE FName IS NULL OR LName IS NULL OR Gender IS NULL
           OR Date_Of_Birth IS NULL OR contact_No IS NULL OR pt_Address IS NULL;
        IF @n > 0
        BEGIN
            SET @m = CONCAT('Migration 001 stopped, nothing was changed: ', @n,
                ' existing patient(s) have missing details. They would count as permanent patients and break the completeness rule. Complete or remove them first.');
            THROW 50002, @m, 1;
        END
    END

    SELECT @n = COUNT(*) FROM dbo.Patients WHERE Gender IS NOT NULL AND Gender NOT IN ('M', 'F');
    IF @n > 0
    BEGIN
        SET @m = CONCAT('Migration 001 stopped, nothing was changed: ', @n, ' patient(s) have a Gender other than M or F.');
        THROW 50003, @m, 1;
    END

    BEGIN TRANSACTION;

    /* ---------------- 1. Bookkeeping table ---------------- */
    IF OBJECT_ID('dbo.SchemaMigration', 'U') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'CREATE TABLE dbo.SchemaMigration (
            migration_Id VARCHAR(100) NOT NULL PRIMARY KEY,
            applied_At   DATETIME2(0) NOT NULL DEFAULT SYSDATETIME());';
        PRINT '[done] created SchemaMigration';
    END
    ELSE PRINT '[skip] SchemaMigration already exists';

    /* ---------------- 2. Patient ID sequence ---------------- */
    IF OBJECT_ID('dbo.seq_Patient_Id', 'SO') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'CREATE SEQUENCE dbo.seq_Patient_Id AS INT START WITH 1 INCREMENT BY 1 NO CACHE;';
        PRINT '[done] created sequence dbo.seq_Patient_Id';
    END
    ELSE PRINT '[skip] sequence dbo.seq_Patient_Id already exists';

    /* ---------------- 3. Remove the old unnamed Gender CHECK ----------------
       SQL Server refuses ALTER COLUMN while a CHECK depends on the column. */
    WHILE 1 = 1
    BEGIN
        SET @ck = NULL;
        SELECT TOP (1) @ck = cc.name
        FROM sys.check_constraints cc
        JOIN sys.columns c ON c.object_id = cc.parent_object_id AND c.column_id = cc.parent_column_id
        WHERE cc.parent_object_id = OBJECT_ID('dbo.Patients')
          AND c.name = 'Gender' AND cc.name <> 'CK_Patients_Gender';
        IF @ck IS NULL BREAK;
        SET @sql = N'ALTER TABLE dbo.Patients DROP CONSTRAINT ' + QUOTENAME(@ck) + N';';
        EXEC sys.sp_executesql @sql;
        PRINT '[done] dropped old Gender check ' + @ck;
    END

    /* ---------------- 4. Patient detail columns become nullable ---------------- */
    IF EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.Patients') AND is_nullable = 0
                 AND name IN ('FName', 'LName', 'Gender', 'Date_Of_Birth', 'contact_No', 'pt_Address'))
    BEGIN
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.Patients ALTER COLUMN FName         VARCHAR(50)  NULL;
            ALTER TABLE dbo.Patients ALTER COLUMN LName         VARCHAR(50)  NULL;
            ALTER TABLE dbo.Patients ALTER COLUMN Gender        CHAR(1)      NULL;
            ALTER TABLE dbo.Patients ALTER COLUMN Date_Of_Birth DATE         NULL;
            ALTER TABLE dbo.Patients ALTER COLUMN contact_No    VARCHAR(20)  NULL;
            ALTER TABLE dbo.Patients ALTER COLUMN pt_Address    VARCHAR(200) NULL;';
        PRINT '[done] Patients detail columns are now nullable';
    END
    ELSE PRINT '[skip] Patients detail columns already nullable';

    /* ---------------- 5. is_Temporary (existing rows become 0 = permanent) ---------------- */
    IF COL_LENGTH('dbo.Patients', 'is_Temporary') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.Patients
            ADD is_Temporary BIT NOT NULL CONSTRAINT DF_Patients_IsTemporary DEFAULT (0);';
        PRINT '[done] added Patients.is_Temporary';
    END
    ELSE PRINT '[skip] Patients.is_Temporary already exists';

    /* ---------------- 6. Patient constraints ---------------- */
    IF OBJECT_ID('dbo.CK_Patients_Gender', 'C') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.Patients
            ADD CONSTRAINT CK_Patients_Gender CHECK (Gender IN (''M'', ''F''));';
        PRINT '[done] added CK_Patients_Gender';
    END
    ELSE PRINT '[skip] CK_Patients_Gender already exists';

    IF OBJECT_ID('dbo.CK_Patients_PermanentComplete', 'C') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.Patients
            ADD CONSTRAINT CK_Patients_PermanentComplete CHECK (
                is_Temporary = 1
                OR (FName IS NOT NULL AND LName IS NOT NULL AND Gender IS NOT NULL
                    AND Date_Of_Birth IS NOT NULL AND contact_No IS NOT NULL AND pt_Address IS NOT NULL));';
        PRINT '[done] added CK_Patients_PermanentComplete';
    END
    ELSE PRINT '[skip] CK_Patients_PermanentComplete already exists';

    IF NOT EXISTS (SELECT 1 FROM sys.default_constraints
                   WHERE parent_object_id = OBJECT_ID('dbo.Patients') AND name = 'DF_Patients_Id')
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.Patients
            ADD CONSTRAINT DF_Patients_Id DEFAULT (NEXT VALUE FOR dbo.seq_Patient_Id) FOR patient_Id;';
        PRINT '[done] patient_Id now defaults to the sequence (explicit imported IDs still allowed)';
    END
    ELSE PRINT '[skip] DF_Patients_Id already exists';

    /* ---------------- 7. Procedure that moves the sequence above the maximum ID.
                          It never moves the sequence backwards. ---------------- */
    SET @sql = N'
CREATE OR ALTER PROCEDURE dbo.usp_ResyncPatientSequence
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @next INT = ISNULL((SELECT MAX(patient_Id) FROM dbo.Patients), 0) + 1;
    DECLARE @cur  INT = (SELECT CONVERT(INT, current_value) FROM sys.sequences WHERE name = ''seq_Patient_Id'');
    IF @cur IS NULL OR @next > @cur
    BEGIN
        DECLARE @s NVARCHAR(200) = N''ALTER SEQUENCE dbo.seq_Patient_Id RESTART WITH '' + CAST(@next AS NVARCHAR(12));
        EXEC sys.sp_executesql @s;
    END
    SELECT @next AS min_next_patient_id;
END';
    EXEC sys.sp_executesql @sql;
    PRINT '[done] procedure dbo.usp_ResyncPatientSequence created/updated';

    EXEC dbo.usp_ResyncPatientSequence;      -- dataset: max ID 1599 -> next ID 1600
    PRINT '[done] patient-ID sequence aligned above the maximum imported ID';

    /* ---------------- 8. AppUser <-> Doctor / Nurse ---------------- */
    IF COL_LENGTH('dbo.AppUser', 'doct_Id') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.AppUser
            ADD doct_Id INT NULL CONSTRAINT FK_AppUser_Doctor REFERENCES dbo.Doctor(doct_Id);';
        PRINT '[done] added AppUser.doct_Id';
    END
    ELSE PRINT '[skip] AppUser.doct_Id already exists';

    IF COL_LENGTH('dbo.AppUser', 'nurse_Id') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.AppUser
            ADD nurse_Id INT NULL CONSTRAINT FK_AppUser_Nurse REFERENCES dbo.Nurse(nurse_Id);';
        PRINT '[done] added AppUser.nurse_Id';
    END
    ELSE PRINT '[skip] AppUser.nurse_Id already exists';

    IF OBJECT_ID('dbo.CK_AppUser_StaffLink', 'C') IS NULL
    BEGIN
        EXEC sys.sp_executesql N'ALTER TABLE dbo.AppUser ADD CONSTRAINT CK_AppUser_StaffLink CHECK (
               (role = ''Doctor'' AND doct_Id IS NOT NULL AND nurse_Id IS NULL)
            OR (role = ''Nurse''  AND nurse_Id IS NOT NULL AND doct_Id IS NULL)
            OR (role NOT IN (''Doctor'', ''Nurse'') AND doct_Id IS NULL AND nurse_Id IS NULL));';
        PRINT '[done] added CK_AppUser_StaffLink';
    END
    ELSE PRINT '[skip] CK_AppUser_StaffLink already exists';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_AppUser_Doctor' AND object_id = OBJECT_ID('dbo.AppUser'))
    BEGIN
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_AppUser_Doctor ON dbo.AppUser(doct_Id) WHERE doct_Id IS NOT NULL;';
        PRINT '[done] added UX_AppUser_Doctor (one login per doctor)';
    END
    ELSE PRINT '[skip] UX_AppUser_Doctor already exists';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_AppUser_Nurse' AND object_id = OBJECT_ID('dbo.AppUser'))
    BEGIN
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_AppUser_Nurse ON dbo.AppUser(nurse_Id) WHERE nurse_Id IS NOT NULL;';
        PRINT '[done] added UX_AppUser_Nurse (one login per nurse)';
    END
    ELSE PRINT '[skip] UX_AppUser_Nurse already exists';

    /* ---------------- 9. Record the migration ---------------- */
    IF NOT EXISTS (SELECT 1 FROM dbo.SchemaMigration WHERE migration_Id = '001_core_identity')
        INSERT INTO dbo.SchemaMigration (migration_Id) VALUES ('001_core_identity');

    COMMIT TRANSACTION;
    PRINT 'Migration 001_core_identity finished successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Migration 001_core_identity FAILED. Everything was rolled back, nothing was changed.';
    THROW;
END CATCH
GO
