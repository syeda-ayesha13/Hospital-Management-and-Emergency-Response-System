using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>
/// Full update of a patient (PUT). Always requires a complete record. If the patient was
/// temporary, a successful update makes the patient permanent.
/// </summary>
public sealed record UpdatePatientDto(
    [Required, StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string FirstName,
    [Required, StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string LastName,
    [Required, RegularExpression(ValidationPatterns.Gender)] string Gender,
    [Required] DateOnly? DateOfBirth,
    [Required, RegularExpression(ValidationPatterns.PhoneNumber)] string ContactNo,
    [Required, StringLength(200, MinimumLength = 1)] string Address);
