using ERS.Core.Models;

namespace ERS.Core.Services
{
    /// <summary>
    /// Input data required to book a new appointment.
    /// </summary>
    public record BookAppointmentRequest(
        int PatientId,
        int DoctorId,
        string Reason,
        DateTime AppointmentDate,
        decimal PaymentAmount,
        PaymentMode PaymentMode,
        AppointmentMode Mode);

    /// <summary>
    /// Optional criteria for querying appointments.
    /// </summary>
    public record AppointmentFilter(
        int? PatientId = null,
        int? DoctorId = null,
        AppointmentStatus? Status = null,
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        AppointmentMode? Mode = null);

    /// <summary>
    /// Aggregated operational metrics for appointments.
    /// </summary>
    public record AppointmentSummary(
        int TotalAppointments,
        int ScheduledCount,
        int CompletedCount,
        int CancelledCount,
        int NoShowCount,
        decimal TotalRevenue,
        double NoShowRatePercent);

    /// <summary>
    /// Manages booking, querying, rescheduling, and lifecycle transitions for appointments.
    /// </summary>
    public interface IAppointmentService
    {
        Appointment Book(BookAppointmentRequest request);
        Appointment? GetById(int id);
        IReadOnlyList<Appointment> GetAll(AppointmentFilter? filter = null);
        IReadOnlyList<Appointment> GetDoctorSchedule(int doctorId, DateTime date);
        IReadOnlyList<Appointment> GetPatientHistory(int patientId);
        Appointment Reschedule(int id, DateTime newDate, int? newDoctorId = null);
        Appointment UpdateStatus(int id, AppointmentStatus status);
        AppointmentSummary GetSummary();
    }
}
