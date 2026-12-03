using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>
/// Input for <c>IPatientService.CreateTemporaryAsync</c> (in-process only, no HTTP endpoint).
/// Every field is optional: only what the caller really knows is stored, nothing is invented.
/// Blank strings are stored as NULL. Fields that are provided must still be valid.
/// </summary>
public sealed record CreateTemporaryPatientDto(
    [StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string? FirstName = null,
    [StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string? LastName = null,
    [RegularExpression(ValidationPatterns.Gender)] string? Gender = null,
    [RegularExpression(ValidationPatterns.PhoneNumber)] string? ContactNo = null);
