# Core & Identity: local setup (secrets are NOT committed)

The committed `appsettings.json` only holds placeholders. Your own values go into **user-secrets**
(stored on your computer, outside the repository). Run these in the VS Code terminal, from the repo root.

```powershell
$p = "source code/ERS/ERS/ERS.csproj"

# 1. one-time: gives the project a secrets store
dotnet user-secrets init --project $p

# 2. your SQL Server (same server name you see in SSMS)
dotnet user-secrets set "ConnectionStrings:HMERS" 'Server=localhost\SQLEXPRESS01;Database=HMERS;Trusted_Connection=True;TrustServerCertificate=True;' --project $p

# 3. a random signing key for the tokens (at least 32 characters)
$b = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($b)) --project $p

# 4. the first Admin, created automatically on startup when no Admin exists yet
dotnet user-secrets set "Seed:AdminUsername" "admin" --project $p
dotnet user-secrets set "Seed:AdminPassword" "ChoosePassword123" --project $p   # 8+ characters, a letter and a digit
```

Check what is stored: `dotnet user-secrets list --project $p`

## Settings
| Key | Meaning |
|---|---|
| `ConnectionStrings:HMERS` | SQL Server connection (Windows authentication by default) |
| `Jwt:Key` | secret used to sign tokens, at least 32 characters, **never commit** |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` | token settings (defaults in `appsettings.json`) |
| `Seed:AdminUsername`, `Seed:AdminPassword` | first Admin. Created only if no Admin exists. Remove the password afterwards if you like |

Other developers use their own secrets; nobody shares a key or a password through Git.

## Token claims
`userId`, `username`, `role`, and `doctorId` / `nurseId` for linked Doctor and Nurse accounts.
Tokens expire after `Jwt:ExpiryMinutes` (UTC).

## Running the API
```powershell
dotnet run --project "source code/ERS/ERS/ERS.csproj"
```
Open `/swagger`, call `POST /api/auth/login` with the seeded Admin, click **Authorize** and paste the token.
The project targets .NET 8. If only a newer runtime is installed, set `$env:DOTNET_ROLL_FORWARD = "Major"` first
(or install the .NET 8 ASP.NET Core runtime).

| Area | Routes | Roles |
|---|---|---|
| Auth | `POST /api/auth/login` | public |
| Users | `GET/POST /api/users` | Admin |
| Patients | `GET /api/patients`, `GET /api/patients/{id}` | all five (role-based view) |
| | `POST /api/patients`, `PUT /api/patients/{id}` | Admin, Receptionist |
| Staff | `GET /api/staff/{doctors,nurses,helpers}[/{id}]` | all five (contactNo: Admin, EmergencyCoordinator) |
| Departments | `GET /api/departments[/{id}]` | all five |
| Shifts | `GET /api/staff/shifts` | Admin, Doctor, Nurse |
| | `POST /api/staff/shifts` | Admin |

## Tests
```powershell
dotnet test "source code/ERS/ERS.slnx"
```
Database tests are skipped unless `HMERS_TEST_CONNECTION` points at a **throw-away copy** of HMERS
(they add patients and shifts). Never point it at the team's working database.
```powershell
$env:HMERS_TEST_CONNECTION = 'Server=localhost\SQLEXPRESS01;Database=HMERS_ApiTest;Trusted_Connection=True;TrustServerCertificate=True;'
```
