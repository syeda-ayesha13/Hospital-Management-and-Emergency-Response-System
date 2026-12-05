
using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>
/// Input for creating a temporary patient.
/// All fields are optional because emergency callers may not know every detail.
/// Provided fields must still pass validation.
/// </summary>
public sealed record CreateTemporaryPatientDto(
    [StringLength(50), RegularExpression(ValidationPatterns.PersonName)]
    string? FirstName = null,

    [StringLength(50), RegularExpression(ValidationPatterns.PersonName)]
    string? LastName = null,

    [RegularExpression(ValidationPatterns.Gender)]
    string? Gender = null,

    [RegularExpression(ValidationPatterns.PhoneNumber)]
    string? ContactNo = null);
