using System.Data;
using System.Data.Common;
using ERS.Core.Models;
using ERS.DTOs;
using ERS.Services;

namespace ERS.Data;

public sealed class ShiftRepository : IShiftRepository
{
    private const string SelectShift = """
        SELECT sh.shift_Id,
               CASE WHEN sh.doct_Id IS NOT NULL THEN 0 WHEN sh.nurse_Id IS NOT NULL THEN 1 ELSE 2 END AS staff_Type,
               COALESCE(sh.doct_Id, sh.nurse_Id, sh.helper_Id) AS staff_Id,
               COALESCE(CONCAT(d.FName, ' ', d.LName), CONCAT(n.FName, ' ', n.LName), CONCAT(h.FName, ' ', h.LName)) AS staff_Name,
               sh.shift_Date, sh.shift_Start, sh.shift_End
        FROM dbo.StaffShift sh
        LEFT JOIN dbo.Doctor  d ON d.doct_Id   = sh.doct_Id
        LEFT JOIN dbo.Nurse   n ON n.nurse_Id  = sh.nurse_Id
        LEFT JOIN dbo.Helpers h ON h.helper_Id = sh.helper_Id
        """;

    private readonly IDbConnectionFactory _factory;

    public ShiftRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<ShiftResponseDto>> SearchAsync(ShiftQuery query, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        var where = new List<string>();
        if (query.Date is DateOnly date)
        {
            where.Add("sh.shift_Date = @date");
            cmd.AddDate("@date", date);
        }

        if (query.StaffType is StaffType type)
        {
            var (_, idColumn) = StaffTables.For(type);
            where.Add(query.StaffId is null ? $"sh.{idColumn} IS NOT NULL" : $"sh.{idColumn} = @staffId");
            cmd.AddInt("@staffId", query.StaffId);
        }

        cmd.CommandText = SelectShift +
                          (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty) +
                          " ORDER BY sh.shift_Date, sh.shift_Start, sh.shift_Id";
        return await ReadAllAsync(cmd, ct);
    }

    public async Task<ShiftInsertResult> InsertIfNoOverlapAsync(
        StaffType staffType, int staffId, DateOnly date, TimeOnly start, TimeOnly end, CancellationToken ct = default)
    {
        var (_, idColumn) = StaffTables.For(staffType);
        var interval = ShiftTimes.Interval(date, start, end);

        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        // A shift lasts at most 24 hours, so only shifts starting the day before, the same day
        // or the day after can overlap. UPDLOCK + HOLDLOCK lock that range until commit.
        await using (var check = conn.CreateCommand())
        {
            check.Transaction = tx;
            check.CommandText =
                "SELECT shift_Id, shift_Date, shift_Start, shift_End FROM dbo.StaffShift WITH (UPDLOCK, HOLDLOCK) " +
                $"WHERE {idColumn} = @staffId AND shift_Date BETWEEN @from AND @to";
            check.AddInt("@staffId", staffId);
            check.AddDate("@from", date.AddDays(-1));
            check.AddDate("@to", date.AddDays(1));
            await using var reader = await check.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var other = ShiftTimes.Interval(reader.GetDate(1), reader.GetTime(2), reader.GetTime(3));
                if (ShiftTimes.Overlap(interval, other))
                {
                    var clash = reader.GetInt32(0);
                    await reader.DisposeAsync();
                    await tx.RollbackAsync(ct);
                    return new ShiftInsertResult(null, clash);
                }
            }
        }

        int newId;
        await using (var insert = conn.CreateCommand())
        {
            insert.Transaction = tx;
            // shift_Id has no IDENTITY in the shared schema, so the next ID is taken under the same lock.
            insert.CommandText = $"""
                DECLARE @id INT = (SELECT ISNULL(MAX(shift_Id), 0) + 1 FROM dbo.StaffShift WITH (UPDLOCK, HOLDLOCK));
                INSERT INTO dbo.StaffShift (shift_Id, {idColumn}, shift_Date, shift_Start, shift_End)
                VALUES (@id, @staffId, @date, @start, @end);
                SELECT @id;
                """;
            insert.AddInt("@staffId", staffId);
            insert.AddDate("@date", date);
            insert.AddTime("@start", start);
            insert.AddTime("@end", end);
            newId = Convert.ToInt32(await insert.ExecuteScalarAsync(ct));
        }

        await tx.CommitAsync(ct);

        await using var read = conn.CreateCommand();
        read.CommandText = SelectShift + " WHERE sh.shift_Id = @id";
        read.AddInt("@id", newId);
        var rows = await ReadAllAsync(read, ct);
        return new ShiftInsertResult(rows[0], null);
    }

    private static async Task<IReadOnlyList<ShiftResponseDto>> ReadAllAsync(DbCommand cmd, CancellationToken ct)
    {
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<ShiftResponseDto>();
        while (await reader.ReadAsync(ct))
        {
            var start = reader.GetTime(5);
            var end = reader.GetTime(6);
            list.Add(new ShiftResponseDto(
                reader.GetInt32(0),
                (StaffType)reader.GetInt32(1),
                reader.GetInt32(2),
                reader.GetString(3),
                reader.GetDate(4),
                start,
                end,
                ShiftTimes.EndsNextDay(start, end)));
        }

        return list;
    }
}
