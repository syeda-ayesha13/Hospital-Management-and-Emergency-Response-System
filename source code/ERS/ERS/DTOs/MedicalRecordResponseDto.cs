
namespace ERS.DTOs;

public sealed record MedicalRecordResponseDto(
    int RecordId,
    int DoctorId,
    int PatientId,
    DateOnly VisitDate,
    decimal CurrentWeight,
    decimal CurrentHeight,
    string CurrentBloodPressure,
    decimal CurrentTemperatureF,
    string Diagnosis,
    string Treatment,
    DateOnly? NextVisit
);
