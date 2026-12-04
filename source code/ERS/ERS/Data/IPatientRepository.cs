namespace ERS.Data;

public interface IPatientRepository
{
    Task<PatientRecord?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<PatientRecord>> GetManyAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken ct = default);

    Task<(IReadOnlyList<PatientRecord> Items, int TotalCount)> SearchAsync(
        string? search,
        bool matchContact,
        int page,
        int pageSize,
        CancellationToken ct = default);

    Task<int?> CreatePermanentAsync(
        PatientValues values,
        CancellationToken ct = default);

    Task<int> CreateTemporaryAsync(
        PatientValues values,
        CancellationToken ct = default);

    Task<bool> UpdateAsync(
        int id,
        PatientValues values,
        CancellationToken ct = default);
}