using ERS.Core.Models;

namespace ERS.Data;

/// <summary>Read-only database access for dbo.Doctor, dbo.Nurse, dbo.Helpers (and their shifts).</summary>
public interface IStaffRepository
{
    Task<bool> ExistsAsync(StaffType type, int id, CancellationToken ct = default);

    /// <summary>Ordered by last name, first name. Search matches names only.</summary>
    Task<IReadOnlyList<StaffRecord>> ListAsync(StaffType type, int? departmentId, string? search, CancellationToken ct = default);

    Task<StaffRecord?> GetByIdAsync(StaffType type, int id, CancellationToken ct = default);

    /// <summary>Several staff members in one query (input must already be distinct and at most 1000).</summary>
    Task<IReadOnlyList<StaffRecord>> GetManyAsync(StaffType type, IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>Shifts of the given type whose shift_Date is between the two dates (inclusive).</summary>
    Task<IReadOnlyList<StaffShiftRecord>> GetShiftsAsync(
        StaffType type, DateOnly from, DateOnly to, int? departmentId, CancellationToken ct = default);
}
