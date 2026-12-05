using ERS.Core.Models;
using ERS.DTOs;

namespace ERS.Services;

/// <summary>
/// Patients (owned by the Core &amp; Identity module, the ONLY writer of the Patients table).
/// Other modules call this interface instead of reading or writing Patients themselves.
/// </summary>
public interface IPatientService
{
    // ===================== SHARED WITH OTHER MODULES =====================

    /// <summary>
    /// One patient in the role-based view of the current user (see <see cref="PatientResponseDto"/>),
    /// or null when unknown. With no logged-in user only the Basic view is returned.
    /// </summary>
    Task<PatientResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>True when a patient (permanent or temporary) with this ID exists.</summary>
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Creates a temporary patient and returns the new patient ID. In-process only, the caller needs
    /// no login. Only the supplied fields are stored (blank becomes NULL), nothing is invented, and
    /// the row is flagged <c>is_Temporary = 1</c>. Throws a validation exception for invalid values.
    /// </summary>
    Task<int> CreateTemporaryAsync(CreateTemporaryPatientDto dto, CancellationToken ct = default);

    /// <summary>One patient as an internal summary (not role-filtered, no contact/address), or null when unknown.</summary>
    Task<PatientSummary?> GetSummaryAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Several patients in ONE query. The result is keyed by PatientId; unknown IDs are simply absent.
    /// Duplicates are ignored, an empty input gives an empty result, and more than 1000 distinct IDs
    /// throw <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    Task<IReadOnlyDictionary<int, PatientSummary>> GetSummariesAsync(
        IReadOnlyCollection<int> ids, CancellationToken ct = default);

    // ===================== USED BY THE PATIENTS CONTROLLER ONLY =====================

    /// <summary>Paged search in the role-based view of the current user.</summary>
    Task<PagedResult<PatientResponseDto>> SearchAsync(PatientQuery query, CancellationToken ct = default);

    /// <summary>Registers a permanent patient (Admin, Receptionist).</summary>
    Task<PatientResponseDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default);

    /// <summary>Full update; makes a temporary patient permanent. Null when the patient does not exist.</summary>
    Task<PatientResponseDto?> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);
}
