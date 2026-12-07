
using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;
using Microsoft.EntityFrameworkCore;

namespace ERS.Services;

public sealed class AppointmentService : IAppointmentService
{
    private readonly HMERSDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IPatientRepository _patients;
    private readonly IStaffRepository _staff;

    private static readonly HashSet<string> PaymentModes =
        new(StringComparer.Ordinal)
        {
            "Cash",
            "Card",
            "Insurance",
            "Digital Wallet"
        };

    private static readonly HashSet<string> AppointmentModes =
        new(StringComparer.Ordinal)
        {
            "In Person",
            "Call",
            "Online"
        };

    public AppointmentService(
        HMERSDbContext db,
        ICurrentUser currentUser,
        IPatientRepository patients,
        IStaffRepository staff)
    {
        _db = db;
        _currentUser = currentUser;
        _patients = patients;
        _staff = staff;
    }

    public async Task<IReadOnlyList<AppointmentResponseDto>> GetAllAsync(
        CancellationToken ct = default)
    {
        var query = _db.Appointments.AsNoTracking();

        if (_currentUser.Role == Roles.Doctor)
        {
            if (_currentUser.DoctorId is null)
                return Array.Empty<AppointmentResponseDto>();

            query = query.Where(a =>
                a.DoctorId == _currentUser.DoctorId.Value);
        }

        return await query
            .OrderBy(a => a.AppointmentDate)
            .Select(a => ToDto(a))
            .ToListAsync(ct);
    }

    public async Task<AppointmentResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var query = _db.Appointments.AsNoTracking()
            .Where(a => a.AppointmentId == id);

        if (_currentUser.Role == Roles.Doctor)
        {
            if (_currentUser.DoctorId is null)
                return null;

            query = query.Where(a =>
                a.DoctorId == _currentUser.DoctorId.Value);
        }

        var appointment = await query.FirstOrDefaultAsync(ct);

        return appointment is null ? null : ToDto(appointment);
    }

    public async Task<AppointmentResponseDto> CreateAsync(

        CreateAppointmentDto dto,
        CancellationToken ct = default)
    {

        ArgumentNullException.ThrowIfNull(dto);

        EnsureManagementAccess();

        ValidateInput(
            dto.PatientId,
            dto.DoctorId,
            dto.Reason,
            dto.AppointmentDate,
            dto.PaymentAmount,
            dto.ModeOfPayment,
            dto.ModeOfAppointment);

        await ValidateReferencesAsync(
            dto.PatientId!.Value,
            dto.DoctorId!.Value,
            ct);

        var appointment = new AppointmentRecord
        {
            PatientId = dto.PatientId.Value,
            DoctorId = dto.DoctorId.Value,
            Reason = dto.Reason!.Trim(),
            AppointmentDate = dto.AppointmentDate!.Value,
            PaymentAmount = dto.PaymentAmount!.Value,
            ModeOfPayment = dto.ModeOfPayment!,
            ModeOfAppointment = dto.ModeOfAppointment!,
            AppointmentStatus = "Scheduled"
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync(ct);

        return ToDto(appointment);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateAppointmentDto dto,
        CancellationToken ct = default)
    {
        EnsureManagementAccess();
        ArgumentNullException.ThrowIfNull(dto);

        var existing = await _db.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == id, ct);

        if (existing is null)
            return false;

        if (existing.AppointmentStatus != "Scheduled")
            throw new ConflictException(
                "Only scheduled appointments can be updated.");

        ValidateInput(
            dto.PatientId,
            dto.DoctorId,
            dto.Reason,
            dto.AppointmentDate,
            dto.PaymentAmount,
            dto.ModeOfPayment,
            dto.ModeOfAppointment);

        await ValidateReferencesAsync(
            dto.PatientId!.Value,
            dto.DoctorId!.Value,
            ct);

        existing.PatientId = dto.PatientId.Value;
        existing.DoctorId = dto.DoctorId.Value;
        existing.Reason = dto.Reason!.Trim();
        existing.AppointmentDate = dto.AppointmentDate!.Value;
        existing.PaymentAmount = dto.PaymentAmount!.Value;
        existing.ModeOfPayment = dto.ModeOfPayment!;
        existing.ModeOfAppointment = dto.ModeOfAppointment!;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CancelAsync(


        int id,
        CancellationToken ct = default)
    {
        EnsureManagementAccess();
        var appointment = await _db.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == id, ct);

        if (appointment is null)
            return false;

        if (appointment.AppointmentStatus != "Scheduled")
            throw new ConflictException(
                "Only scheduled appointments can be cancelled.");

        appointment.AppointmentStatus = "Cancelled";

        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static void ValidateInput(
        int? patientId,
        int? doctorId,
        string? reason,
        DateOnly? appointmentDate,
        int? paymentAmount,
        string? paymentMode,
        string? appointmentMode)
    {
        var errors = new ErrorBag();

        if (patientId is null or <= 0)
            errors.Add("patientId", "A valid patientId is required.");

        if (doctorId is null or <= 0)
            errors.Add("doctorId", "A valid doctorId is required.");

        if (string.IsNullOrWhiteSpace(reason))
            errors.Add("reason", "Reason is required.");
        else if (reason.Trim().Length > 50)
            errors.Add("reason", "Reason cannot exceed 50 characters.");

        if (appointmentDate is null)
            errors.Add("appointmentDate", "Appointment date is required.");

        if (paymentAmount is null or < 0)
            errors.Add("paymentAmount", "Payment amount must be zero or greater.");

        if (paymentMode is null || !PaymentModes.Contains(paymentMode))
            errors.Add("modeOfPayment", "Invalid payment mode.");

        if (appointmentMode is null || !AppointmentModes.Contains(appointmentMode))
            errors.Add("modeOfAppointment", "Invalid appointment mode.");

        errors.ThrowIfAny();
    }

    private async Task ValidateReferencesAsync(
        int patientId,
        int doctorId,
        CancellationToken ct)
    {
        var patient = await _patients.GetByIdAsync(patientId, ct);

        if (patient is null)
            throw new NotFoundException($"Patient {patientId} was not found.");

        if (patient.IsTemporary)
        {
            var errors = new ErrorBag();
            errors.Add(
                "patientId",
                "Temporary emergency patients cannot be booked for routine appointments.");
            errors.ThrowIfAny();
        }

        if (!await _staff.ExistsAsync(StaffType.Doctor, doctorId, ct))
            throw new NotFoundException($"Doctor {doctorId} was not found.");
    }

    private static AppointmentResponseDto ToDto(AppointmentRecord a)
    {
        return new AppointmentResponseDto(
            a.AppointmentId,
            a.PatientId,
            a.DoctorId,
            a.Reason,
            a.AppointmentDate,
            a.PaymentAmount,
            a.ModeOfPayment,
            a.ModeOfAppointment,
            a.AppointmentStatus);
    }

    private void EnsureManagementAccess()
    {
        if (_currentUser.Role != Roles.Admin &&
            _currentUser.Role != Roles.Receptionist)
        {
            throw new ForbiddenException(
                "Only Admin and Receptionist can manage appointments.");
        }
    }
}
