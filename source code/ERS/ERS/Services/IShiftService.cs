using ERS.DTOs;

namespace ERS.Services;

/// <summary>Staff shifts (internal to the Core &amp; Identity module; other modules use IStaffService.GetOnDutyAsync).</summary>
public interface IShiftService
{
    Task<IReadOnlyList<ShiftResponseDto>> SearchAsync(ShiftQuery query, CancellationToken ct = default);

    /// <summary>Throws ValidationFailedException (400), NotFoundException when the staff member does not
    /// exist (404) or ConflictException when the shift overlaps another shift of the same person (409).</summary>
    Task<ShiftResponseDto> CreateAsync(CreateShiftDto dto, CancellationToken ct = default);
}
