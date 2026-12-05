/* =====================================================================
   verify_migration_001.sql   -   READ ONLY, safe on any database.
   Changes nothing. Shows one table: every expected object with PASS / FAIL.
   Run it, then send the result grid (or a screenshot) to the reviewer.
   ===================================================================== */
USE HMERS;
GO
SET NOCOUNT ON;

IF OBJECT_ID('tempdb..#v') IS NOT NULL DROP TABLE #v;
CREATE TABLE #v (
    id INT IDENTITY(1,1), check_name VARCHAR(80), expected VARCHAR(60), actual VARCHAR(60),
    status AS (CASE WHEN expected = actual THEN 'PASS' ELSE 'FAIL' END));

DECLARE @n INT, @s NVARCHAR(MAX);

-- 1 migration recorded
INSERT #v (check_name, expected, actual)
SELECT 'SchemaMigration has 001_core_identity', '1',
       CAST((SELECT COUNT(*) FROM dbo.SchemaMigration WHERE migration_Id = '001_core_identity') AS VARCHAR(20));

-- 2 patient detail columns nullable (expect 6)
INSERT #v (check_name, expected, actual)
SELECT 'Patients: 6 detail columns nullable', '6',
       CAST((SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Patients') AND is_nullable = 1
             AND name IN ('FName','LName','Gender','Date_Of_Birth','contact_No','pt_Address')) AS VARCHAR(20));

-- 3 is_Temporary NOT NULL
INSERT #v (check_name, expected, actual)
SELECT 'Patients.is_Temporary exists and is NOT NULL', '1',
       CAST((SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Patients')
             AND name = 'is_Temporary' AND is_nullable = 0) AS VARCHAR(20));

-- 4 named constraints + default
INSERT #v (check_name, expected, actual)
SELECT 'CK_Patients_Gender exists', '1', CAST(CASE WHEN OBJECT_ID('dbo.CK_Patients_Gender','C') IS NULL THEN 0 ELSE 1 END AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'CK_Patients_PermanentComplete exists', '1', CAST(CASE WHEN OBJECT_ID('dbo.CK_Patients_PermanentComplete','C') IS NULL THEN 0 ELSE 1 END AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'DF_Patients_Id default (sequence) exists', '1',
       CAST((SELECT COUNT(*) FROM sys.default_constraints WHERE parent_object_id = OBJECT_ID('dbo.Patients') AND name = 'DF_Patients_Id') AS VARCHAR(20));

-- 5 constraints are trusted (really enforced on existing rows)
INSERT #v (check_name, expected, actual)
SELECT 'Patients CHECK constraints are trusted', '0',
       CAST((SELECT COUNT(*) FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('dbo.Patients') AND is_not_trusted = 1) AS VARCHAR(20));

-- 6 no leftover unnamed Gender CHECK
INSERT #v (check_name, expected, actual)
SELECT 'No old unnamed Gender CHECK left', '0',
       CAST((SELECT COUNT(*) FROM sys.check_constraints cc
             JOIN sys.columns c ON c.object_id = cc.parent_object_id AND c.column_id = cc.parent_column_id
             WHERE cc.parent_object_id = OBJECT_ID('dbo.Patients') AND c.name = 'Gender'
               AND cc.name <> 'CK_Patients_Gender') AS VARCHAR(20));

-- 7 sequence and procedure
INSERT #v (check_name, expected, actual)
SELECT 'Sequence seq_Patient_Id exists', '1', CAST((SELECT COUNT(*) FROM sys.sequences WHERE name = 'seq_Patient_Id') AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'Procedure usp_ResyncPatientSequence exists', '1', CAST(CASE WHEN OBJECT_ID('dbo.usp_ResyncPatientSequence','P') IS NULL THEN 0 ELSE 1 END AS VARCHAR(20));

-- 8 sequence is not below the highest patient ID (it must never hand out an existing ID)
INSERT #v (check_name, expected, actual)
SELECT 'Sequence current_value >= MAX(patient_Id)', 'YES',
       CASE WHEN (SELECT CONVERT(INT, current_value) FROM sys.sequences WHERE name = 'seq_Patient_Id')
                 >= (SELECT MAX(patient_Id) FROM dbo.Patients) THEN 'YES' ELSE 'NO' END;

-- 9 AppUser links
INSERT #v (check_name, expected, actual)
SELECT 'AppUser.doct_Id and nurse_Id exist', '2',
       CAST((SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppUser') AND name IN ('doct_Id','nurse_Id')) AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'AppUser FKs to Doctor and Nurse', '2',
       CAST((SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.AppUser')
             AND name IN ('FK_AppUser_Doctor','FK_AppUser_Nurse')) AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'CK_AppUser_StaffLink exists', '1', CAST(CASE WHEN OBJECT_ID('dbo.CK_AppUser_StaffLink','C') IS NULL THEN 0 ELSE 1 END AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'AppUser unique filtered indexes (doctor, nurse)', '2',
       CAST((SELECT COUNT(*) FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.AppUser')
             AND name IN ('UX_AppUser_Doctor','UX_AppUser_Nurse') AND is_unique = 1 AND has_filter = 1) AS VARCHAR(20));

-- 10 patient data untouched
INSERT #v (check_name, expected, actual)
SELECT 'Patients: no incomplete PERMANENT rows', '0',
       CAST((SELECT COUNT(*) FROM dbo.Patients WHERE is_Temporary = 0 AND
             (FName IS NULL OR LName IS NULL OR Gender IS NULL OR Date_Of_Birth IS NULL OR contact_No IS NULL OR pt_Address IS NULL)) AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'Imported patients keep IDs 100..1599 (count)', '1500',
       CAST((SELECT COUNT(*) FROM dbo.Patients WHERE patient_Id BETWEEN 100 AND 1599) AS VARCHAR(20));
INSERT #v (check_name, expected, actual)
SELECT 'Tables referencing Patients (FKs still intact)', '6',
       CAST((SELECT COUNT(*) FROM sys.foreign_keys WHERE referenced_object_id = OBJECT_ID('dbo.Patients')) AS VARCHAR(20));

SELECT id, check_name, expected, actual, status FROM #v ORDER BY id;
SELECT CASE WHEN EXISTS (SELECT 1 FROM #v WHERE status = 'FAIL') THEN 'SOME CHECKS FAILED' ELSE 'ALL CHECKS PASSED' END AS overall,
       (SELECT COUNT(*) FROM #v WHERE status = 'PASS') AS passed,
       (SELECT COUNT(*) FROM #v WHERE status = 'FAIL') AS failed;
GO
