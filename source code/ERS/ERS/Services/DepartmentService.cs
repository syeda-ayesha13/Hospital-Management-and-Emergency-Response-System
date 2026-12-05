using ERS.Data;
using ERS.DTOs;

namespace ERS.Services;

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departments;

    public DepartmentService(IDepartmentRepository departments) => _departments = departments;

    public Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync(CancellationToken ct = default) =>
        _departments.GetAllAsync(ct);

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        await _departments.GetByIdAsync(id, ct) is not null;

    public Task<DepartmentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _departments.GetByIdAsync(id, ct);
}
