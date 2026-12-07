
using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;
using Microsoft.EntityFrameworkCore;

namespace ERS.Services;

public sealed class MedicalRecordService : IMedicalRecordService
{
    private readonly HMERSDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IPatientRepository _patients;
    private readonly IStaffRepository _staff;

    public MedicalRecordService(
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

    public async Task<IReadOnlyList<MedicalRecordResponseDto>> GetAllAsync(
        CancellationToken ct = default)
    {
        var query = _db.MedicalRecords.AsNoTracking();

        if (_currentUser.Role == Roles.Doctor)
        {
            if (_currentUser.DoctorId is null)
                return Array.Empty<MedicalRecordResponseDto>();

            query = query.Where(r =>
                r.DoctorId == _currentUser.DoctorId.Value);
        }

        return await query
            .OrderByDescending(r => r.VisitDate)
            .Select(r => ToDto(r))
            .ToListAsync(ct);
    }

    public async Task<MedicalRecordResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var query = _db.MedicalRecords.AsNoTracking()
            .Where(r => r.RecordId == id);

        if (_currentUser.Role == Roles.Doctor)
        {
            if (_currentUser.DoctorId is null)
                return null;

            query = query.Where(r =>
                r.DoctorId == _currentUser.DoctorId.Value);
        }

        var record = await query.FirstOrDefaultAsync(ct);

        return record is null ? null : ToDto(record);
    }

    public async Task<MedicalRecordResponseDto> CreateAsync(
        CreateMedicalRecordDto dto,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var errors = new ErrorBag();

        if (_currentUser.Role != Roles.Doctor ||
            _currentUser.DoctorId is null)
        {
            throw new ConflictException(
                "Only authenticated doctors can create medical records.");
        }

        if (dto.DoctorId != _currentUser.DoctorId)
            errors.Add("doctorId",
                "You can only create records under your own doctor ID.");

        if (dto.PatientId is null or <= 0)
            errors.Add("patientId", "A valid patient ID is required.");

        if (dto.VisitDate is null)
            errors.Add("visitDate", "Visit date is required.");

        if (string.IsNullOrWhiteSpace(dto.CurrentBloodPressure))
            errors.Add("currentBloodPressure",
                "Blood pressure is required.");

        if (string.IsNullOrWhiteSpace(dto.Diagnosis))
            errors.Add("diagnosis", "Diagnosis is required.");

        if (string.IsNullOrWhiteSpace(dto.Treatment))
            errors.Add("treatment", "Treatment is required.");

        errors.ThrowIfAny();

        var patient = await _patients.GetByIdAsync(
            dto.PatientId!.Value, ct);

        if (patient is null)
            throw new NotFoundException(
                $"Patient {dto.PatientId} was not found.");

        if (!await _staff.ExistsAsync(
            StaffType.Doctor, _currentUser.DoctorId.Value, ct))
        {
            throw new NotFoundException(
                $"Doctor {_currentUser.DoctorId} was not found.");
        }

        var record = new MedicalRecordRecord
        {
            DoctorId = _currentUser.DoctorId.Value,
            PatientId = dto.PatientId.Value,
            VisitDate = dto.VisitDate.Value,
            CurrentWeight = dto.CurrentWeight!.Value,
            CurrentHeight = dto.CurrentHeight!.Value,
            CurrentBloodPressure = dto.CurrentBloodPressure!.Trim(),
            CurrentTemperatureF = dto.CurrentTemperatureF!.Value,
            Diagnosis = dto.Diagnosis!.Trim(),
            Treatment = dto.Treatment!.Trim(),
            NextVisit = dto.NextVisit
        };

        _db.MedicalRecords.Add(record);
        await _db.SaveChangesAsync(ct);

        return ToDto(record);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateMedicalRecordDto dto,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (_currentUser.Role != Roles.Doctor ||
            _currentUser.DoctorId is null)
        {
            throw new ConflictException(
                "Only authenticated doctors can update medical records.");
        }

        var record = await _db.MedicalRecords.FirstOrDefaultAsync(
            r => r.RecordId == id &&
                 r.DoctorId == _currentUser.DoctorId.Value,
            ct);

        if (record is null)
            return false;

        var errors = new ErrorBag();

        if (string.IsNullOrWhiteSpace(dto.CurrentBloodPressure))
            errors.Add("currentBloodPressure",
                "Blood pressure is required.");

        if (string.IsNullOrWhiteSpace(dto.Diagnosis))
            errors.Add("diagnosis", "Diagnosis is required.");

        if (string.IsNullOrWhiteSpace(dto.Treatment))
            errors.Add("treatment", "Treatment is required.");

        errors.ThrowIfAny();

        record.CurrentWeight = dto.CurrentWeight!.Value;
        record.CurrentHeight = dto.CurrentHeight!.Value;
        record.CurrentBloodPressure = dto.CurrentBloodPressure!.Trim();
        record.CurrentTemperatureF = dto.CurrentTemperatureF!.Value;
        record.Diagnosis = dto.Diagnosis!.Trim();
        record.Treatment = dto.Treatment!.Trim();
        record.NextVisit = dto.NextVisit;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static MedicalRecordResponseDto ToDto(
        MedicalRecordRecord r)
    {
        return new MedicalRecordResponseDto(
            r.RecordId,
            r.DoctorId,
            r.PatientId,
            r.VisitDate,
            r.CurrentWeight,
            r.CurrentHeight,
            r.CurrentBloodPressure,
            r.CurrentTemperatureF,
            r.Diagnosis,
            r.Treatment,
            r.NextVisit);
    }
}
