using System.Data;
using System.Data.Common;
using ERS.Core.Models;
using ERS.Middleware;
using Microsoft.Data.SqlClient;

namespace ERS.Data;

public sealed class UserRepository : IUserRepository
{
    private const string Columns = "user_Id, username, password_Hash, role, doct_Id, nurse_Id, created_At";

    private readonly IDbConnectionFactory _factory;

    public UserRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Columns} FROM dbo.AppUser WHERE username = @username";
        AddText(cmd, "@username", username);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? Map(reader) : null;
    }

    public async Task<IReadOnlyList<AppUser>> ListAsync(CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Columns} FROM dbo.AppUser ORDER BY user_Id";
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var users = new List<AppUser>();
        while (await reader.ReadAsync(ct))
        {
            users.Add(Map(reader));
        }

        return users;
    }

    public async Task<AppUser> CreateAsync(string username, string passwordHash, string role,
                                           int? doctorId, int? nurseId, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "INSERT INTO dbo.AppUser (username, password_Hash, role, doct_Id, nurse_Id) " +
            "OUTPUT INSERTED.user_Id, INSERTED.created_At " +
            "VALUES (@username, @hash, @role, @doctorId, @nurseId)";
        AddText(cmd, "@username", username);
        AddText(cmd, "@hash", passwordHash);
        AddText(cmd, "@role", role);
        AddInt(cmd, "@doctorId", doctorId);
        AddInt(cmd, "@nurseId", nurseId);

        try
        {
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            await reader.ReadAsync(ct);
            return new AppUser
            {
                UserId = reader.GetInt32(0),
                Username = username,
                PasswordHash = passwordHash,
                Role = role,
                DoctorId = doctorId,
                NurseId = nurseId,
                CreatedAt = reader.GetDateTime(1)
            };
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)    // unique constraint / unique index
        {
            if (ex.Message.Contains("UX_AppUser_Doctor", StringComparison.OrdinalIgnoreCase))
            {
                throw new ConflictException("That doctor already has a login.");
            }

            if (ex.Message.Contains("UX_AppUser_Nurse", StringComparison.OrdinalIgnoreCase))
            {
                throw new ConflictException("That nurse already has a login.");
            }

            throw new ConflictException("That username is already taken.");
        }
    }

    public async Task<bool> AnyAdminAsync(CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT TOP (1) 1 FROM dbo.AppUser WHERE role = 'Admin'";
        return await cmd.ExecuteScalarAsync(ct) is not null;
    }

    public Task<bool> DoctorExistsAsync(int id, CancellationToken ct = default) =>
        ExistsAsync("SELECT TOP (1) 1 FROM dbo.Doctor WHERE doct_Id = @id", id, ct);

    public Task<bool> NurseExistsAsync(int id, CancellationToken ct = default) =>
        ExistsAsync("SELECT TOP (1) 1 FROM dbo.Nurse WHERE nurse_Id = @id", id, ct);

    private async Task<bool> ExistsAsync(string sql, int id, CancellationToken ct)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        AddInt(cmd, "@id", id);
        return await cmd.ExecuteScalarAsync(ct) is not null;
    }

    private static AppUser Map(DbDataReader r) => new()
    {
        UserId = r.GetInt32(0),
        Username = r.GetString(1),
        PasswordHash = r.GetString(2),
        Role = r.GetString(3),
        DoctorId = r.IsDBNull(4) ? null : r.GetInt32(4),
        NurseId = r.IsDBNull(5) ? null : r.GetInt32(5),
        CreatedAt = r.GetDateTime(6)
    };

    private static void AddText(DbCommand cmd, string name, string value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.DbType = DbType.String;
        p.Value = value;
        cmd.Parameters.Add(p);
    }

    private static void AddInt(DbCommand cmd, string name, int? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.DbType = DbType.Int32;
        p.Value = (object?)value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }
}
