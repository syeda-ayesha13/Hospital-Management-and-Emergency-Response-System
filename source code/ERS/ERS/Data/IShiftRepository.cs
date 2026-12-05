using ERS.Core.Models;
using ERS.DTOs;

namespace ERS.Data;

/// <summary>Result of an insert attempt: the new shift, or the existing shift it would overlap.</summary>
public sealed record ShiftInsertResult(ShiftResponseDto? Created, int? ClashingShiftId);

/// <summary>Database access for dbo.StaffShift.</summary>
public interface IShiftRepository
{
    Task<IReadOnlyList<ShiftResponseDto>> SearchAsync(ShiftQuery query, CancellationToken ct = default);

    /// <summary>
    /// In ONE serializable transaction: checks the person's shifts for an overlap and, if there is none,
    /// inserts the shift with the next shift ID. Two simultaneous requests can therefore not both succeed.
    /// </summary>
    Task<ShiftInsertResult> InsertIfNoOverlapAsync(
        StaffType staffType, int staffId, DateOnly date, TimeOnly start, TimeOnly end, CancellationToken ct = default);
}
