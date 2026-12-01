using ERS.Core.Models;

namespace ERS.DTOs;

/// <summary>A staff member whose shift covers a given moment. No contact details.
/// Times are hospital local time; an overnight shift ends on the next calendar day.</summary>
public sealed record OnDutyStaffDto(
    StaffType StaffType,
    int StaffId,
    string FirstName,
    string LastName,
    int DepartmentId,
    int ShiftId,
    DateTime ShiftStartsAt,
    DateTime ShiftEndsAt);
