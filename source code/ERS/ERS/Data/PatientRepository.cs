using System.Data.Common;

namespace ERS.Data;

public sealed class PatientRepository : IPatientRepository
{
    private const string Columns =
        "patient_Id, is_Temporary, FName, LName, Gender, Date_Of_Birth, contact_No, pt_Address";

    private readonly IDbConnectionFactory _factory;

    public PatientRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<PatientRecord?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Columns} FROM dbo.Patients WHERE patient_Id = @id";
        cmd.AddInt("@id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? Map(reader) : null;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT TOP (1) 1 FROM dbo.Patients WHERE patient_Id = @id";
        cmd.AddInt("@id", id);
        return await cmd.ExecuteScalarAsync(ct) is not null;
    }

    public async Task<IReadOnlyList<PatientRecord>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        if (ids.Count == 0)
        {
            return Array.Empty<PatientRecord>();
        }

        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            $"SELECT {Columns} FROM dbo.Patients " +
            "WHERE patient_Id IN (SELECT CAST([value] AS INT) FROM OPENJSON(@ids))";
        cmd.AddIdList("@ids", ids);
        return await ReadAllAsync(cmd, ct);
    }

    public async Task<(IReadOnlyList<PatientRecord> Items, int TotalCount)> SearchAsync(
        string? search, bool matchContact, int page, int pageSize, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();

        var where = string.Empty;
        if (!string.IsNullOrWhiteSpace(search))
        {
            where =
                "WHERE (FName LIKE @s ESCAPE '\\' OR LName LIKE @s ESCAPE '\\' " +
                "OR CONCAT(FName, ' ', LName) LIKE @s ESCAPE '\\'" +
                (matchContact ? " OR contact_No LIKE @s ESCAPE '\\'" : string.Empty) + ")";
            cmd.AddText("@s", DbCommandExtensions.LikeContains(search.Trim()));
        }

        cmd.CommandText =
            $"SELECT {Columns}, COUNT(*) OVER () AS total_Count FROM dbo.Patients {where} " +
            "ORDER BY patient_Id OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY";
        cmd.AddInt("@skip", (page - 1) * pageSize);
        cmd.AddInt("@take", pageSize);

        var items = new List<PatientRecord>();
        var total = 0;
        await using (var reader = await cmd.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
                total = reader.GetInt32(8);
            }
        }

        if (items.Count == 0 && page > 1)
        {
            // Past the last page: the window function returned no row, so count separately.
            cmd.CommandText = $"SELECT COUNT(*) FROM dbo.Patients {where}";
            total = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
        }

        return (items, total);
    }

    public async Task<int?> CreatePermanentAsync(PatientValues values, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        // UPDLOCK + HOLDLOCK keep two simultaneous registrations of the same person from both succeeding.
        cmd.CommandText = """
            SET XACT_ABORT ON;
            DECLARE @out TABLE (id INT);
            BEGIN TRANSACTION;
            IF NOT EXISTS (SELECT 1 FROM dbo.Patients WITH (UPDLOCK, HOLDLOCK)
                           WHERE FName = @f AND LName = @l AND Date_Of_Birth = @dob AND contact_No = @c)
                INSERT INTO dbo.Patients (FName, LName, Gender, Date_Of_Birth, contact_No, pt_Address, is_Temporary)
                OUTPUT INSERTED.patient_Id INTO @out
                VALUES (@f, @l, @g, @dob, @c, @a, 0);
            COMMIT TRANSACTION;
            SELECT id FROM @out;
            """;
        AddValues(cmd, values);
        var result = await cmd.ExecuteScalarAsync(ct);
        return result is null or DBNull ? null : Convert.ToInt32(result);
    }

    public async Task<int> CreateTemporaryAsync(PatientValues values, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "INSERT INTO dbo.Patients (FName, LName, Gender, Date_Of_Birth, contact_No, pt_Address, is_Temporary) " +
            "OUTPUT INSERTED.patient_Id VALUES (@f, @l, @g, @dob, @c, @a, 1)";
        AddValues(cmd, values);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    }

    public async Task<bool> UpdateAsync(int id, PatientValues values, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "UPDATE dbo.Patients SET FName = @f, LName = @l, Gender = @g, Date_Of_Birth = @dob, " +
            "contact_No = @c, pt_Address = @a, is_Temporary = 0 WHERE patient_Id = @id";
        AddValues(cmd, values);
        cmd.AddInt("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    private static void AddValues(DbCommand cmd, PatientValues v)
    {
        cmd.AddText("@f", v.FirstName);
        cmd.AddText("@l", v.LastName);
        cmd.AddText("@g", v.Gender);
        cmd.AddDate("@dob", v.DateOfBirth);
        cmd.AddText("@c", v.ContactNo);
        cmd.AddText("@a", v.Address);
    }

    private static async Task<IReadOnlyList<PatientRecord>> ReadAllAsync(DbCommand cmd, CancellationToken ct)
    {
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<PatientRecord>();
        while (await reader.ReadAsync(ct))
        {
            list.Add(Map(reader));
        }

        return list;
    }

    private static PatientRecord Map(DbDataReader r) => new(
        r.GetInt32(0),
        r.GetBoolean(1),
        r.GetStringOrNull(2),
        r.GetStringOrNull(3),
        r.GetStringOrNull(4),
        r.GetDateOrNull(5),
        r.GetStringOrNull(6),
        r.GetStringOrNull(7));
}
