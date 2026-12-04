using ERS.Core.Models;

namespace ERS.Core.Services
{
    /// <summary>
    /// Input data required to schedule/record a surgery.
    /// </summary>
    public record CreateSurgeryRecordRequest(
        int PatientId,
        int SurgeonId,
        string SurgeryType,
        DateTime SurgeryDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int RoomNo,
        int NurseId,
        int HelperId,
        string? Notes = null);

    /// <summary>
    /// Input data used to update an existing surgery record.
    /// </summary>
    public record UpdateSurgeryRecordRequest(
        int SurgeonId,
        string SurgeryType,
        DateTime SurgeryDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int RoomNo,
        int NurseId,
        int HelperId,
        string? Notes = null);

    /// <summary>
    /// Input data used to reschedule a surgery and optionally reassign its operating room.
    /// </summary>
    public record RescheduleSurgeryRequest(
        DateTime SurgeryDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int? RoomNo = null);

    /// <summary>
    /// Optional criteria for querying surgery records.
    /// </summary>
    public record SurgeryRecordFilter(
        int? PatientId = null,
        int? SurgeonId = null,
        int? NurseId = null,
        int? HelperId = null,
        int? RoomNo = null,
        string? SurgeryType = null,
        DateTime? FromDate = null,
        DateTime? ToDate = null);

    /// <summary>
    /// Frequency breakdown for a surgery type.
    /// </summary>
    public record SurgeryTypeCount(string SurgeryType, int Count);

    /// <summary>
    /// Aggregated operational metrics across surgery records.
    /// </summary>
    public record SurgeryRecordSummary(
        int TotalSurgeries,
        int UniquePatients,
        int UniqueSurgeons,
        int RoomsUsed,
        int OvernightSurgeries,
        double AverageDurationMinutes,
        IReadOnlyList<SurgeryTypeCount> TopSurgeryTypes);

    /// <summary>
    /// Manages creation, scheduling conflict checks, querying, updates, and metrics for surgery records.
    /// </summary>
    public interface ISurgeryRecordService
    {
        SurgeryRecord Create(CreateSurgeryRecordRequest request);
        SurgeryRecord? GetById(int id);
        IReadOnlyList<SurgeryRecord> GetAll(SurgeryRecordFilter? filter = null);
        IReadOnlyList<SurgeryRecord> GetPatientHistory(int patientId);
        IReadOnlyList<SurgeryRecord> GetSurgeonSchedule(int surgeonId, DateTime date);
        IReadOnlyList<SurgeryRecord> GetRoomSchedule(int roomNo, DateTime date);
        SurgeryRecord Update(int id, UpdateSurgeryRecordRequest request);
        SurgeryRecord Reschedule(int id, RescheduleSurgeryRequest request);
        SurgeryRecord UpdateNotes(int id, string? notes);
        void Delete(int id);
        SurgeryRecordSummary GetSummary();
    }
}
