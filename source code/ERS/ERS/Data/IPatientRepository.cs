
namespace ERS.Data;

/// <summary>Database access for dbo.Patients.</summary>
public interface IPatientRepository
{
    Task<PatientRecord?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>Fetches multiple patients in one query.</summary>
    Task<IReadOnlyList<PatientRecord>> GetManyAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken ct = default);

    /// <summary>Searches patients and returns one page with total count.</summary>
    Task<(IReadOnlyList<PatientRecord> Items, int TotalCount)> SearchAsync(
        string? search,
        bool matchContact,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>Creates a permanent patient; null indicates a duplicate.</summary>
    Task<int?> CreatePermanentAsync(
        PatientValues values,
        CancellationToken ct = default);

    /// <summary>Creates a temporary patient.</summary>
    Task<int> CreateTemporaryAsync(
        PatientValues values,
        CancellationToken ct = default);

    /// <summary>Updates a patient and marks them as permanent.</summary>
    Task<bool> UpdateAsync(
        int id,
        PatientValues values,
        CancellationToken ct = default);
}
