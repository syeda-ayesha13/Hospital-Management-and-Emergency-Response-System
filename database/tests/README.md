# Migration 001: how to test it on a COPY

Never test on the real `HMERS` database. These steps build a throw-away database
`HMERS_MigTest` that looks exactly like a database before the migration.

> **Never run the baseline `database/schema.sql` on `HMERS`.** It drops and recreates every table.
> Below it is run only after its database name is swapped to `HMERS_MigTest`.

## 1. Create the swapped copies (VS Code terminal, repo root)
```powershell
$t = $env:TEMP
(git show origin/main:database/schema.sql) -join "`n" -replace '\bHMERS\b','HMERS_MigTest' | Set-Content "$t\schema_migtest.sql" -Encoding utf8
(Get-Content database\load_data.py -Raw) -replace 'DATABASE\s*=\s*"HMERS"','DATABASE = "HMERS_MigTest"' | Set-Content "$t\load_migtest.py" -Encoding utf8
(Get-Content database\migrations\001_core_identity.sql -Raw) -replace 'USE HMERS;','USE HMERS_MigTest;' | Set-Content "$t\migration_migtest.sql" -Encoding utf8
(Get-Content database\tests\verify_migration_001.sql -Raw) -replace 'USE HMERS;','USE HMERS_MigTest;' | Set-Content "$t\verify_migtest.sql" -Encoding utf8
(Get-Content database\tests\test_migration_001.sql -Raw) -replace 'USE HMERS;','USE HMERS_MigTest;' | Set-Content "$t\test_migtest.sql" -Encoding utf8
explorer $t
```
Open `load_migtest.py` and check the `SERVER = ...` line is the same server you use for HMERS.

## 2. Run in this order
| # | What | Where | Expected |
|---|---|---|---|
| 1 | `schema_migtest.sql` | SSMS, F5 | "HMERS schema created successfully" |
| 2 | `python "$env:TEMP\load_migtest.py"` (from the repo root, Excel file present) | terminal | every table `OK` |
| 3 | `migration_migtest.sql` | SSMS, F5 | `[done] ...` lines, then "finished successfully" |
| 4 | `migration_migtest.sql` **again** | SSMS, F5 | only `[skip] ...` lines, no errors (proves it is re-runnable) |
| 5 | `verify_migtest.sql` | SSMS, F5 | `ALL CHECKS PASSED` |
| 6 | `test_migtest.sql` | SSMS, F5 | `ALL TESTS PASSED` |

Take a screenshot of the result grids of steps 3 to 6 and send them to the reviewer.
Steps 5 and 6 are the "migration test results".

## 3. Only after the results are accepted: your real database
Run `database/tests/verify_migration_001.sql` on `HMERS` first (read-only). Then run the migration
(`database/migrations/001_core_identity.sql`) on `HMERS`; because it checks every step it only adds
what is missing (for example the old Gender CHECK that the first version failed to drop).
Run the verify script again: `ALL CHECKS PASSED`.
Do NOT run `test_migration_001.sql` on `HMERS` (it uses up patient-ID numbers).

## 4. Clean up
```sql
USE master; DROP DATABASE HMERS_MigTest;
```
