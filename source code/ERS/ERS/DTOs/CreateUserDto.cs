using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>Admin creates a login. Doctor accounts need DoctorId, Nurse accounts need NurseId,
/// every other role must have neither (checked in UserRules).</summary>
public sealed record CreateUserDto(
    [property: Required, StringLength(50, MinimumLength = 3)] string Username,
    [property: Required, StringLength(100, MinimumLength = 8)] string Password,
    [property: Required] string Role,
    int? DoctorId,
    int? NurseId);
