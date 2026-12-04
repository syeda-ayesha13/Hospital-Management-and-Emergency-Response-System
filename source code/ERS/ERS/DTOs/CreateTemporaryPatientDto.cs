using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

public sealed record CreateTemporaryPatientDto(
    [StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string? FirstName = null,
    [StringLength(50), RegularExpression(ValidationPatterns.PersonName)] string? LastName = null,
    [RegularExpression(ValidationPatterns.Gender)] string? Gender = null,
    [RegularExpression(ValidationPatterns.PhoneNumber)] string? ContactNo = null);