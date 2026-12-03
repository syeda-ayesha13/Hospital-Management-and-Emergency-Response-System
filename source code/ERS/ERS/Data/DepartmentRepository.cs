using ERS.DTOs;

namespace ERS.Data;

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly IDbConnectionFactory _factory;

    public DepartmentRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT dept_Id, dept_Name FROM dbo.Department ORDER BY dept_Name";
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<DepartmentResponseDto>();
        while (await reader.ReadAsync(ct))
        {
            list.Add(new DepartmentResponseDto(reader.GetInt32(0), reader.GetString(1)));
        }

        return list;
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _factory.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT dept_Id, dept_Name FROM dbo.Department WHERE dept_Id = @id";
        cmd.AddInt("@id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? new DepartmentResponseDto(reader.GetInt32(0), reader.GetString(1)) : null;
    }
}
