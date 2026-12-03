using ERS.Core.Models;

namespace ERS.DTOs;

/// <summary>A staff shift. EndsNextDay is true for overnight shifts (ShiftEnd &lt;= ShiftStart).</summary>
public sealed record ShiftResponseDto(
    int ShiftId,
    StaffType StaffType,
    int StaffId,
    string StaffName,
    DateOnly ShiftDate,
    TimeOnly ShiftStart,
    TimeOnly ShiftEnd,
    bool EndsNextDay);
