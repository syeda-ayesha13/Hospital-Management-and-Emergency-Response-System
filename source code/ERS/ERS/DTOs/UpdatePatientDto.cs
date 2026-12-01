using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

/// <summary>
/// Full update of a patient (PUT). Always requires a complete record. If the patient was
/// temporary, a successful update makes the patient permanent.
/// </summary>
public sealed record UpdatePatientDto(
    [property: Required, StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string FirstName,
    [property: Required, StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string LastName,
    [property: Required, RegularExpression(ValidationPatterns.Gender)] string Gender,
    [property: Required] DateOnly? DateOfBirth,
    [property: Required, RegularExpression(ValidationPatterns.PhoneNumber)] string ContactNo,
    [property: Required, StringLength(200, MinimumLength = 1)] string Address);
