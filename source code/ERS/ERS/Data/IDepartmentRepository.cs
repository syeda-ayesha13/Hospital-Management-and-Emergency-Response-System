using ERS.DTOs;

namespace ERS.Data;

/// <summary>Read-only access to dbo.Department.</summary>
public interface IDepartmentRepository
{
    Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<DepartmentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
}
