
using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

public sealed record CreateMedicalRecordDto(
    [Required] int? DoctorId,
    [Required] int? PatientId,
    [Required] DateOnly? VisitDate,
    [Required, Range(0, 9999.9)] decimal? CurrentWeight,
    [Required, Range(0, 999.9)] decimal? CurrentHeight,
    [Required, StringLength(10)] string? CurrentBloodPressure,
    [Required, Range(0, 999.9)] decimal? CurrentTemperatureF,
    [Required, StringLength(100)] string? Diagnosis,
    [Required, StringLength(200)] string? Treatment,
    DateOnly? NextVisit
);
