using System.ComponentModel.DataAnnotations;
using ERS.Data;
using ERS.DTOs;

namespace ERS.Services;

public sealed class EmergencyPatientService
{
    private readonly IPatientRepository _patients;

    public EmergencyPatientService(IPatientRepository patients)
    {
        _patients = patients;
    }

    public async Task<int> CreateTemporaryAsync(
        CreateTemporaryPatientDto dto,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var errors = new List<ValidationResult>();

        if (!Validator.TryValidateObject(
            dto, new ValidationContext(dto), errors, true))
        {
            throw new ValidationException(
                string.Join("; ", errors.Select(e => e.ErrorMessage)));
        }

        var values = new PatientValues(
            string.IsNullOrWhiteSpace(dto.FirstName) ? null : dto.FirstName.Trim(),
            string.IsNullOrWhiteSpace(dto.LastName) ? null : dto.LastName.Trim(),
            string.IsNullOrWhiteSpace(dto.Gender) ? null : dto.Gender.Trim(),
            null,
            string.IsNullOrWhiteSpace(dto.ContactNo) ? null : dto.ContactNo.Trim(),
            null
        );

        return await _patients.CreateTemporaryAsync(values, ct);
    }
}