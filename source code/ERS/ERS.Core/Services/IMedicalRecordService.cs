using ERS.Core.Models;

namespace ERS.Core.Services
{
    /// <summary>
    /// Input data required to create a new medical record.
    /// </summary>
    public record CreateMedicalRecordRequest(
        int PatientId,
        int DoctorId,
        DateTime VisitDate,
        decimal WeightKg,
        decimal HeightCm,
        string BloodPressure,
        decimal TemperatureF,
        string Diagnosis,
        string Treatment,
        DateTime? NextVisit = null);

    /// <summary>
    /// Input data used to update an existing medical record.
    /// </summary>
    public record UpdateMedicalRecordRequest(
        int DoctorId,
        DateTime VisitDate,
        decimal WeightKg,
        decimal HeightCm,
        string BloodPressure,
        decimal TemperatureF,
        string Diagnosis,
        string Treatment,
        DateTime? NextVisit = null);

    /// <summary>
    /// Input data used to update only the vital signs on a medical record.
    /// </summary>
    public record UpdateVitalsRequest(
        decimal WeightKg,
        decimal HeightCm,
        string BloodPressure,
        decimal TemperatureF);

    /// <summary>
    /// Optional criteria for querying medical records.
    /// </summary>
    public record MedicalRecordFilter(
        int? PatientId = null,
        int? DoctorId = null,
        string? Diagnosis = null,
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        bool? FollowUpRequired = null);

    /// <summary>
    /// Frequency breakdown for a diagnosis across medical records.
    /// </summary>
    public record DiagnosisCount(string Diagnosis, int Count);

    /// <summary>
    /// Aggregated clinical metrics across recorded medical visits.
    /// </summary>
    public record MedicalRecordSummary(
        int TotalRecords,
        int UniquePatients,
        int FollowUpsScheduled,
        int FeverCases,
        decimal AverageWeightKg,
        decimal AverageTemperatureF,
        IReadOnlyList<DiagnosisCount> TopDiagnoses);

    /// <summary>
    /// Manages creation, querying, clinical updates, follow-ups, and analytics for medical records.
    /// </summary>
    public interface IMedicalRecordService
    {
        MedicalRecord Create(CreateMedicalRecordRequest request);
        MedicalRecord? GetById(int id);
        IReadOnlyList<MedicalRecord> GetAll(MedicalRecordFilter? filter = null);
        IReadOnlyList<MedicalRecord> GetPatientHistory(int patientId);
        IReadOnlyList<MedicalRecord> GetDoctorRecords(int doctorId, DateTime? fromDate = null, DateTime? toDate = null);
        IReadOnlyList<MedicalRecord> GetUpcomingFollowUps(DateTime? asOfDate = null);
        MedicalRecord Update(int id, UpdateMedicalRecordRequest request);
        MedicalRecord UpdateVitals(int id, UpdateVitalsRequest request);
        MedicalRecord ScheduleFollowUp(int id, DateTime? nextVisitDate);
        void Delete(int id);
        MedicalRecordSummary GetSummary();
    }
}
