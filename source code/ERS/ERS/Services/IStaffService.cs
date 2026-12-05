using ERS.Core.Models;
using ERS.DTOs;

namespace ERS.Services;

/// <summary>
/// Doctors, nurses and helpers (owned by the Core &amp; Identity module).
/// Other modules call this interface instead of reading Doctor/Nurse/Helpers/StaffShift themselves.
/// </summary>
public interface IStaffService
{
    // ===================== SHARED WITH OTHER MODULES =====================

    /// <summary>True when a doctor with this ID exists.</summary>
    Task<bool> DoctorExistsAsync(int id, CancellationToken ct = default);

    /// <summary>True when a nurse with this ID exists.</summary>
    Task<bool> NurseExistsAsync(int id, CancellationToken ct = default);

    /// <summary>True when a helper with this ID exists.</summary>
    Task<bool> HelperExistsAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// True when the doctor exists AND is a surgeon (Doctor.surgeon_Type is not NULL).
    /// Returns false for an unknown doctor too; call <see cref="DoctorExistsAsync"/> first
    /// when the two cases must be told apart.
    /// </summary>
    Task<bool> IsSurgeonAsync(int doctorId, CancellationToken ct = default);

    /// <summary>One doctor as an internal summary (not role-filtered), or null when unknown.</summary>
    Task<DoctorSummary?> GetDoctorSummaryAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Several doctors in ONE query. The result is keyed by DoctorId; unknown IDs are simply
    /// absent. Duplicates are ignored, an empty input gives an empty result, and more than
    /// 1000 distinct IDs throw <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    Task<IReadOnlyDictionary<int, DoctorSummary>> GetDoctorSummariesAsync(
        IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// Staff of the given type whose shift covers <paramref name="at"/> (start &lt;= at &lt; end).
    /// An overnight shift (end &lt;= start) ends on the next day, so a shift that began on the
    /// previous day is included. <paramref name="at"/> is hospital local time. No contact details.
    /// </summary>
    Task<IReadOnlyList<OnDutyStaffDto>> GetOnDutyAsync(
        StaffType staffType, DateTime at, int? departmentId = null, CancellationToken ct = default);

    // ===================== USED BY THE STAFF CONTROLLER ONLY =====================
    // These return the role-filtered API shape (ContactNo only for Admin and EmergencyCoordinator).

    Task<IReadOnlyList<DoctorResponseDto>> GetDoctorsAsync(StaffQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<NurseResponseDto>> GetNursesAsync(StaffQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<HelperResponseDto>> GetHelpersAsync(StaffQuery query, CancellationToken ct = default);

    Task<DoctorResponseDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default);
    Task<NurseResponseDto?> GetNurseByIdAsync(int id, CancellationToken ct = default);
    Task<HelperResponseDto?> GetHelperByIdAsync(int id, CancellationToken ct = default);
}
