using System.Data.Common;
using ERS.Core.Models;

namespace ERS.Data;

public sealed class StaffRepository : IStaffRepository
{
    private readonly IDbConnectionFactory _factory;

    public StaffRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<bool> ExistsAsync(StaffType type, int id, CancellationToken ct = default)
    {
        var (table, idColumn) = StaffTables.For(type);
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT TOP (1) 1 FROM {table} WHERE {idColumn} = @id";
        cmd.AddInt("@id", id);
        return await cmd.ExecuteScalarAsync(ct) is not null;
    }

    public async Task<IReadOnlyList<StaffRecord>> ListAsync(
        StaffType type, int? departmentId, string? search, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        var where = new List<string>();
        if (departmentId is int dept)
        {
            where.Add("s.dept_Id = @dept");
            cmd.AddInt("@dept", dept);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            where.Add("(s.FName LIKE @s ESCAPE '\\' OR s.LName LIKE @s ESCAPE '\\' " +
                      "OR CONCAT(s.FName, ' ', s.LName) LIKE @s ESCAPE '\\')");
            cmd.AddText("@s", DbCommandExtensions.LikeContains(search.Trim()));
        }

        cmd.CommandText = Select(type) +
                          (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty) +
                          " ORDER BY s.LName, s.FName, 2";
        return await ReadAllAsync(cmd, type, ct);
    }

    public async Task<StaffRecord?> GetByIdAsync(StaffType type, int id, CancellationToken ct = default)
    {
        var (_, idColumn) = StaffTables.For(type);
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = Select(type) + $" WHERE s.{idColumn} = @id";
        cmd.AddInt("@id", id);
        var rows = await ReadAllAsync(cmd, type, ct);
        return rows.Count > 0 ? rows[0] : null;
    }

    public async Task<IReadOnlyList<StaffRecord>> GetManyAsync(
        StaffType type, IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        if (ids.Count == 0)
        {
            return Array.Empty<StaffRecord>();
        }

        var (_, idColumn) = StaffTables.For(type);
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = Select(type) +
                          $" WHERE s.{idColumn} IN (SELECT CAST([value] AS INT) FROM OPENJSON(@ids))";
        cmd.AddIdList("@ids", ids);
        return await ReadAllAsync(cmd, type, ct);
    }

    public async Task<IReadOnlyList<StaffShiftRecord>> GetShiftsAsync(
        StaffType type, DateOnly from, DateOnly to, int? departmentId, CancellationToken ct = default)
    {
        var (table, idColumn) = StaffTables.For(type);
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            $"SELECT sh.shift_Id, s.{idColumn}, s.FName, s.LName, s.dept_Id, sh.shift_Date, sh.shift_Start, sh.shift_End " +
            $"FROM dbo.StaffShift sh JOIN {table} s ON s.{idColumn} = sh.{idColumn} " +
            "WHERE sh.shift_Date BETWEEN @from AND @to" +
            (departmentId is null ? string.Empty : " AND s.dept_Id = @dept");
        cmd.AddDate("@from", from);
        cmd.AddDate("@to", to);
        cmd.AddInt("@dept", departmentId);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<StaffShiftRecord>();
        while (await reader.ReadAsync(ct))
        {
            list.Add(new StaffShiftRecord(
                reader.GetInt32(0), type, reader.GetInt32(1), reader.GetString(2), reader.GetString(3),
                reader.GetInt32(4), reader.GetDate(5), reader.GetTime(6), reader.GetTime(7)));
        }

        return list;
    }

    private static string Select(StaffType type)
    {
        var (table, idColumn) = StaffTables.For(type);
        var doctorColumns = type == StaffType.Doctor ? "s.surgeon_Type, s.office_No" : "NULL, NULL";
        return $"SELECT s.{idColumn}, s.dept_Id, d.dept_Name, s.FName, s.LName, s.Gender, s.contact_No, {doctorColumns} " +
               $"FROM {table} s JOIN dbo.Department d ON d.dept_Id = s.dept_Id";
    }

    private static async Task<IReadOnlyList<StaffRecord>> ReadAllAsync(DbCommand cmd, StaffType type, CancellationToken ct)
    {
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<StaffRecord>();
        while (await reader.ReadAsync(ct))
        {
            list.Add(new StaffRecord(
                type,
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                reader.GetStringOrNull(7),
                reader.GetIntOrNull(8)));
        }

        return list;
    }
}
