namespace ERS.Data;

/// <summary>Database access for dbo.Patients. Only PatientService uses it.</summary>
public interface IPatientRepository
{
    Task<PatientRecord?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>Rows for the given IDs in one query (input must already be distinct and at most 1000).</summary>
    Task<IReadOnlyList<PatientRecord>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>One page ordered by patient ID. <paramref name="matchContact"/> also matches contact numbers.</summary>
    Task<(IReadOnlyList<PatientRecord> Items, int TotalCount)> SearchAsync(
        string? search, bool matchContact, int page, int pageSize, CancellationToken ct = default);

    /// <summary>Inserts a permanent patient unless one with the same first name, last name, date of birth
    /// and contact number exists. Returns the new ID, or null for a duplicate. Duplicate check and insert
    /// run in one transaction.</summary>
    Task<int?> CreatePermanentAsync(PatientValues values, CancellationToken ct = default);

    /// <summary>Inserts a temporary patient (is_Temporary = 1); the ID comes from dbo.seq_Patient_Id.</summary>
    Task<int> CreateTemporaryAsync(PatientValues values, CancellationToken ct = default);

    /// <summary>Full update that also sets is_Temporary = 0. False when the patient does not exist.</summary>
    Task<bool> UpdateAsync(int id, PatientValues values, CancellationToken ct = default);
}
