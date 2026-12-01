/* =====================================================================
   test_migration_001.sql   -   RUN ONLY ON A TEST COPY (e.g. HMERS_MigTest)
   Inserts test rows, checks the rules accept/reject correctly, then ROLLS
   EVERYTHING BACK. Rows are removed, but the patient-ID sequence does use up
   a few numbers, which is why this must never run on the real database.
   ===================================================================== */
USE HMERS;
GO
SET NOCOUNT ON;
SET XACT_ABORT OFF;       -- a rejected row must not kill the whole test

IF OBJECT_ID('tempdb..#c') IS NOT NULL DROP TABLE #c;
IF OBJECT_ID('tempdb..#t') IS NOT NULL DROP TABLE #t;
CREATE TABLE #c (id INT IDENTITY(1,1), test VARCHAR(100), expected VARCHAR(6), stmt NVARCHAR(MAX));
CREATE TABLE #t (id INT IDENTITY(1,1), test VARCHAR(100), expected VARCHAR(6), actual VARCHAR(6), detail NVARCHAR(300) NULL,
                 result AS (CASE WHEN expected = actual THEN 'PASS' ELSE 'FAIL' END));

DECLARE @doc INT = (SELECT TOP 1 doct_Id  FROM dbo.Doctor ORDER BY doct_Id);
DECLARE @nur INT = (SELECT TOP 1 nurse_Id FROM dbo.Nurse  ORDER BY nurse_Id);
DECLARE @doc2 INT = (SELECT TOP 1 doct_Id FROM dbo.Doctor WHERE doct_Id <> @doc ORDER BY doct_Id);

-- ---- patients ----
INSERT #c (test, expected, stmt) VALUES
('Permanent patient, complete (ID from sequence)', 'ACCEPT', N'INSERT INTO dbo.Patients (FName,LName,Gender,Date_Of_Birth,contact_No,pt_Address) VALUES (N''Test'',N''Permanent'',''M'',''1990-01-01'',''923001234567'',N''Lahore'')'),
('Temporary patient, everything unknown',          'ACCEPT', N'INSERT INTO dbo.Patients (is_Temporary) VALUES (1)'),
('Temporary patient, only gender known',           'ACCEPT', N'INSERT INTO dbo.Patients (Gender,is_Temporary) VALUES (''F'',1)'),
('Imported-style explicit ID is allowed',          'ACCEPT', N'INSERT INTO dbo.Patients (patient_Id,FName,LName,Gender,Date_Of_Birth,contact_No,pt_Address) VALUES (900000,N''Test'',N''Explicit'',''F'',''1985-05-05'',''923001111111'',N''Karachi'')'),
('Permanent patient missing address',              'REJECT', N'INSERT INTO dbo.Patients (FName,LName,Gender,Date_Of_Birth,contact_No) VALUES (N''Test'',N''NoAddress'',''F'',''1992-02-02'',''923002222222'')'),
('Permanent patient with only a first name',       'REJECT', N'INSERT INTO dbo.Patients (FName) VALUES (N''OnlyName'')'),
('Invalid gender, even for temporary',             'REJECT', N'INSERT INTO dbo.Patients (Gender,is_Temporary) VALUES (''X'',1)');

-- ---- app users (password_Hash is a dummy) ----
INSERT #c (test, expected, stmt) VALUES
('Admin account, no staff link',                   'ACCEPT', N'INSERT INTO dbo.AppUser (username,password_Hash,role) VALUES (N''t_admin'',N''x'',N''Admin'')'),
('Doctor account linked to a doctor',              'ACCEPT', CONCAT(N'INSERT INTO dbo.AppUser (username,password_Hash,role,doct_Id) VALUES (N''t_doc'',N''x'',N''Doctor'',', @doc, N')')),
('Nurse account linked to a nurse',                'ACCEPT', CONCAT(N'INSERT INTO dbo.AppUser (username,password_Hash,role,nurse_Id) VALUES (N''t_nur'',N''x'',N''Nurse'',', @nur, N')')),
('Doctor account WITHOUT doctor link',             'REJECT', N'INSERT INTO dbo.AppUser (username,password_Hash,role) VALUES (N''t_bad1'',N''x'',N''Doctor'')'),
('Doctor account linked to a nurse',               'REJECT', CONCAT(N'INSERT INTO dbo.AppUser (username,password_Hash,role,nurse_Id) VALUES (N''t_bad2'',N''x'',N''Doctor'',', @nur, N')')),
('Receptionist with a doctor link',                'REJECT', CONCAT(N'INSERT INTO dbo.AppUser (username,password_Hash,role,doct_Id) VALUES (N''t_bad3'',N''x'',N''Receptionist'',', @doc2, N')')),
('Second login for the same doctor',               'REJECT', CONCAT(N'INSERT INTO dbo.AppUser (username,password_Hash,role,doct_Id) VALUES (N''t_bad4'',N''x'',N''Doctor'',', @doc, N')')),
('Doctor linked to a doctor that does not exist',  'REJECT', N'INSERT INTO dbo.AppUser (username,password_Hash,role,doct_Id) VALUES (N''t_bad5'',N''x'',N''Doctor'',99999999)');

BEGIN TRANSACTION;

DECLARE @id INT, @test VARCHAR(100), @exp VARCHAR(6), @stmt NVARCHAR(MAX);
DECLARE cur CURSOR LOCAL FAST_FORWARD FOR SELECT id, test, expected, stmt FROM #c ORDER BY id;
OPEN cur;
FETCH NEXT FROM cur INTO @id, @test, @exp, @stmt;
WHILE @@FETCH_STATUS = 0
BEGIN
    BEGIN TRY
        EXEC sys.sp_executesql @stmt;
        INSERT #t (test, expected, actual) VALUES (@test, @exp, 'ACCEPT');
    END TRY
    BEGIN CATCH
        INSERT #t (test, expected, actual, detail) VALUES (@test, @exp, 'REJECT', LEFT(ERROR_MESSAGE(), 300));
    END CATCH
    FETCH NEXT FROM cur INTO @id, @test, @exp, @stmt;
END
CLOSE cur; DEALLOCATE cur;

-- ---- sequence checks (done before the rollback) ----
DECLARE @firstId INT = (SELECT patient_Id FROM dbo.Patients WHERE LName = N'Permanent');
INSERT #t (test, expected, actual, detail)
VALUES ('First new patient gets an ID of 1600 or higher', 'ACCEPT',
        CASE WHEN @firstId >= 1600 THEN 'ACCEPT' ELSE 'REJECT' END, CONCAT('new patient_Id = ', @firstId));

ROLLBACK TRANSACTION;

-- ---- nothing must remain ----
INSERT #t (test, expected, actual, detail)
VALUES ('All test rows were rolled back', 'ACCEPT',
        CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.Patients WHERE LName IN (N'Permanent',N'Explicit'))
              AND NOT EXISTS (SELECT 1 FROM dbo.AppUser WHERE username LIKE N't[_]%') THEN 'ACCEPT' ELSE 'REJECT' END, NULL);

SELECT id, test, expected, actual, result, detail FROM #t ORDER BY id;
SELECT CASE WHEN EXISTS (SELECT 1 FROM #t WHERE result = 'FAIL') THEN 'SOME TESTS FAILED' ELSE 'ALL TESTS PASSED' END AS overall,
       (SELECT COUNT(*) FROM #t WHERE result = 'PASS') AS passed,
       (SELECT COUNT(*) FROM #t WHERE result = 'FAIL') AS failed;
GO
