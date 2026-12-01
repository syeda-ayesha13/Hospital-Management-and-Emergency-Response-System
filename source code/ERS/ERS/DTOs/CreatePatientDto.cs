using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>Request to register a permanent patient. Every field is required.</summary>
public sealed record CreatePatientDto(
    [property: Required, StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string FirstName,
    [property: Required, StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string LastName,
    [property: Required, RegularExpression(ValidationPatterns.Gender)] string Gender,
    // Nullable only so [Required] can detect a missing value. The service also rejects a
    // future date and a date more than 120 years ago.
    [property: Required] DateOnly? DateOfBirth,
    [property: Required, RegularExpression(ValidationPatterns.PhoneNumber)] string ContactNo,
    [property: Required, StringLength(200, MinimumLength = 1)] string Address);
