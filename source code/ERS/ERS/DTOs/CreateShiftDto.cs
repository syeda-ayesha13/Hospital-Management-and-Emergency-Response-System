using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>
/// New shift (Admin). Exactly one of DoctorId / NurseId / HelperId must be set (checked in the service).
/// A ShiftEnd that is earlier than or equal to ShiftStart means the shift ends on the next day;
/// ShiftEnd equal to ShiftStart is rejected.
/// </summary>
public sealed record CreateShiftDto(
    int? DoctorId,
    int? NurseId,
    int? HelperId,
    // Nullable only so [Required] can detect a missing value.
    [Required] DateOnly? ShiftDate,
    [Required] TimeOnly? ShiftStart,
    [Required] TimeOnly? ShiftEnd);
