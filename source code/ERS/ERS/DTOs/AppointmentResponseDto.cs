
namespace ERS.DTOs;

public sealed record AppointmentResponseDto(
    int AppointmentId,
    int PatientId,
    int DoctorId,
    string Reason,
    DateOnly AppointmentDate,
    int PaymentAmount,
    string ModeOfPayment,
    string ModeOfAppointment,
    string AppointmentStatus);
