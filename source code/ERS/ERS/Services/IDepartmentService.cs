using ERS.DTOs;

namespace ERS.Services;

/// <summary>Departments (owned by the Core &amp; Identity module). Departments are read-only here.</summary>
public interface IDepartmentService
{
    /// <summary>All departments, ordered by name.</summary>
    Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync(CancellationToken ct = default);

    /// <summary>True when a department with this ID exists.</summary>
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>One department, or null when it does not exist. (Used by GET /api/departments/{id}.)</summary>
    Task<DepartmentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
}
