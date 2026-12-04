using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;

namespace ERS.Services;

public sealed class StaffService : IStaffService
{
    public const int MaxBatchSize = 1000;

    private readonly IStaffRepository _staff;
    private readonly IDepartmentService _departments;
    private readonly ICurrentUser _user;

    public StaffService(IStaffRepository staff, IDepartmentService departments, ICurrentUser user)
    {
        _staff = staff;
        _departments = departments;
        _user = user;
    }

    /// <summary>Staff contact numbers are shown only to Admin and EmergencyCoordinator.</summary>
    public static bool CanSeeStaffContact(ICurrentUser user) =>
        user.IsAuthenticated && user.Role is Roles.Admin or Roles.EmergencyCoordinator;

    // ===================== shared lookups =====================

    public Task<bool> DoctorExistsAsync(int id, CancellationToken ct = default) => _staff.ExistsAsync(StaffType.Doctor, id, ct);
    public Task<bool> NurseExistsAsync(int id, CancellationToken ct = default) => _staff.ExistsAsync(StaffType.Nurse, id, ct);
    public Task<bool> HelperExistsAsync(int id, CancellationToken ct = default) => _staff.ExistsAsync(StaffType.Helper, id, ct);

    public async Task<bool> IsSurgeonAsync(int doctorId, CancellationToken ct = default) =>
        (await _staff.GetByIdAsync(StaffType.Doctor, doctorId, ct))?.SurgeonType is not null;

    public async Task<DoctorSummary?> GetDoctorSummaryAsync(int id, CancellationToken ct = default)
    {
        var row = await _staff.GetByIdAsync(StaffType.Doctor, id, ct);
        return row is null ? null : ToSummary(row);
    }

    public async Task<IReadOnlyDictionary<int, DoctorSummary>> GetDoctorSummariesAsync(
        IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var distinct = ids.Distinct().ToList();
        if (distinct.Count > MaxBatchSize)
        {
            throw new ArgumentOutOfRangeException(nameof(ids), $"At most {MaxBatchSize} distinct IDs per call.");
        }

        var rows = await _staff.GetManyAsync(StaffType.Doctor, distinct, ct);
        return rows.ToDictionary(r => r.StaffId, ToSummary);
    }

    public async Task<IReadOnlyList<OnDutyStaffDto>> GetOnDutyAsync(
        StaffType staffType, DateTime at, int? departmentId = null, CancellationToken ct = default)
    {
        // A shift lasts at most 24 hours, so only shifts that started on 'at' or the day before can cover it.
        var day = DateOnly.FromDateTime(at);
        var shifts = await _staff.GetShiftsAsync(staffType, day.AddDays(-1), day, departmentId, ct);

        return shifts
            .Where(s => ShiftTimes.Covers(s.ShiftDate, s.ShiftStart, s.ShiftEnd, at))
            .Select(s =>
            {
                var (start, end) = ShiftTimes.Interval(s.ShiftDate, s.ShiftStart, s.ShiftEnd);
                return new OnDutyStaffDto(s.StaffType, s.StaffId, s.FirstName, s.LastName,
                                          s.DepartmentId, s.ShiftId, start, end);
            })
            .OrderBy(s => s.DepartmentId).ThenBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.StaffId)
            .ToList();
    }

    // ===================== StaffController =====================

    public async Task<IReadOnlyList<DoctorResponseDto>> GetDoctorsAsync(StaffQuery query, CancellationToken ct = default) =>
        (await ListAsync(StaffType.Doctor, query, ct)).Select(ToDoctor).ToList();

    public async Task<IReadOnlyList<NurseResponseDto>> GetNursesAsync(StaffQuery query, CancellationToken ct = default) =>
        (await ListAsync(StaffType.Nurse, query, ct)).Select(ToNurse).ToList();

    public async Task<IReadOnlyList<HelperResponseDto>> GetHelpersAsync(StaffQuery query, CancellationToken ct = default) =>
        (await ListAsync(StaffType.Helper, query, ct)).Select(ToHelper).ToList();

    public async Task<DoctorResponseDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default) =>
        await _staff.GetByIdAsync(StaffType.Doctor, id, ct) is { } r ? ToDoctor(r) : null;

    public async Task<NurseResponseDto?> GetNurseByIdAsync(int id, CancellationToken ct = default) =>
        await _staff.GetByIdAsync(StaffType.Nurse, id, ct) is { } r ? ToNurse(r) : null;

    public async Task<HelperResponseDto?> GetHelperByIdAsync(int id, CancellationToken ct = default) =>
        await _staff.GetByIdAsync(StaffType.Helper, id, ct) is { } r ? ToHelper(r) : null;

    private async Task<IReadOnlyList<StaffRecord>> ListAsync(StaffType type, StaffQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.Search is { Length: > 100 })
        {
            var errors = new ErrorBag();
            errors.Add("search", "search must be at most 100 characters.");
            errors.ThrowIfAny();
        }

        if (query.DepartmentId is int dept && !await _departments.ExistsAsync(dept, ct))
        {
            throw new NotFoundException($"Department {dept} was not found.");
        }

        return await _staff.ListAsync(type, query.DepartmentId, query.Search, ct);
    }

    private string? Contact(StaffRecord r) => CanSeeStaffContact(_user) ? r.ContactNo : null;

    private DoctorResponseDto ToDoctor(StaffRecord r) => new(
        r.StaffId, r.DepartmentId, r.DepartmentName, r.FirstName, r.LastName, r.Gender, Contact(r), r.SurgeonType, r.OfficeNo);

    private NurseResponseDto ToNurse(StaffRecord r) => new(
        r.StaffId, r.DepartmentId, r.DepartmentName, r.FirstName, r.LastName, r.Gender, Contact(r));

    private HelperResponseDto ToHelper(StaffRecord r) => new(
        r.StaffId, r.DepartmentId, r.DepartmentName, r.FirstName, r.LastName, r.Gender, Contact(r));

    private static DoctorSummary ToSummary(StaffRecord r) =>
        new(r.StaffId, r.DepartmentId, r.DepartmentName, r.FirstName, r.LastName, r.SurgeonType);
}
