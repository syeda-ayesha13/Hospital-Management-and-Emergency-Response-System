using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>Admin creates a login. Doctor accounts need DoctorId, Nurse accounts need NurseId,
/// every other role must have neither (checked in UserRules).</summary>
public sealed record CreateUserDto(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [Required] string Role,
    int? DoctorId,
    int? NurseId);
