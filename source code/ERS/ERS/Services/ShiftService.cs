using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;

namespace ERS.Services;

public sealed class ShiftService : IShiftService
{
    private readonly IShiftRepository _shifts;
    private readonly IStaffRepository _staff;

    public ShiftService(IShiftRepository shifts, IStaffRepository staff)
    {
        _shifts = shifts;
        _staff = staff;
    }

    public Task<IReadOnlyList<ShiftResponseDto>> SearchAsync(ShiftQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.StaffId is not null && query.StaffType is null)
        {
            var errors = new ErrorBag();
            errors.Add("staffType", "staffType is required when staffId is given.");
            errors.ThrowIfAny();
        }

        return _shifts.SearchAsync(query, ct);
    }

    public async Task<ShiftResponseDto> CreateAsync(CreateShiftDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var (staffType, staffId) = Validate(dto);

        if (!await _staff.ExistsAsync(staffType, staffId, ct))
        {
            throw new NotFoundException($"{staffType} {staffId} was not found.");
        }

        var result = await _shifts.InsertIfNoOverlapAsync(
            staffType, staffId, dto.ShiftDate!.Value, dto.ShiftStart!.Value, dto.ShiftEnd!.Value, ct);

        return result.Created
               ?? throw new ConflictException(
                   $"The shift overlaps shift {result.ClashingShiftId} of the same {staffType.ToString().ToLowerInvariant()}.");
    }

    /// <summary>Pure checks (no database): exactly one staff ID, date and times present, start != end.</summary>
    public static (StaffType Type, int Id) Validate(CreateShiftDto dto)
    {
        var errors = new ErrorBag();
        var given = new List<(StaffType, int)>();
        if (dto.DoctorId is int d) given.Add((StaffType.Doctor, d));
        if (dto.NurseId is int n) given.Add((StaffType.Nurse, n));
        if (dto.HelperId is int h) given.Add((StaffType.Helper, h));
        if (given.Count != 1)
        {
            errors.Add("staff", "Exactly one of doctorId, nurseId or helperId must be given.");
        }

        if (dto.ShiftDate is null) errors.Add("shiftDate", "shiftDate is required.");
        if (dto.ShiftStart is null) errors.Add("shiftStart", "shiftStart is required.");
        if (dto.ShiftEnd is null) errors.Add("shiftEnd", "shiftEnd is required.");
        if (dto.ShiftStart is { } s && dto.ShiftEnd is { } e && s == e)
        {
            errors.Add("shiftEnd", "shiftEnd must differ from shiftStart (an earlier end means the next day).");
        }

        errors.ThrowIfAny();
        return given[0];
    }
}
