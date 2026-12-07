
using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

public sealed record CreateAppointmentDto(
    [Required] int? PatientId,
    [Required] int? DoctorId,
    [Required, StringLength(50)] string? Reason,
    [Required] DateOnly? AppointmentDate,
    [Required, Range(0, int.MaxValue)] int? PaymentAmount,
    [Required, StringLength(30)] string? ModeOfPayment,
    [Required, StringLength(20)] string? ModeOfAppointment);
