using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Services;

namespace ERS.Tests.CoreIdentity;

/// <summary>Against a test copy of HMERS (see DatabaseFactAttribute). Each run adds a few patients.</summary>
public class PatientServiceDatabaseTests
{
    private static PatientService Service(ICurrentUser user) =>
        new(new PatientRepository(TestDatabase.Factory()), user, TimeProvider.System);

    [DatabaseFact]
    public async Task Temporary_patient_is_created_without_login_and_converted_by_full_update()
    {
        var anonymous = Service(new FakeCurrentUser());
        var id = await anonymous.CreateTemporaryAsync(new CreateTemporaryPatientDto(FirstName: " Unknown-Caller ", Gender: "M"));
        Assert.True(id >= 1600, "new IDs come from the sequence, above the imported 100..1599");

        // no user -> Basic view only
        var basic = await anonymous.GetByIdAsync(id);
        Assert.NotNull(basic);
        Assert.True(basic!.IsTemporary);
        Assert.Null(basic.FirstName);

        // internal summary: stored values, blanks are NULL, nothing invented
        var summary = await anonymous.GetSummaryAsync(id);
        Assert.Equal("Unknown-Caller", summary!.FirstName);
        Assert.Null(summary.LastName);
        Assert.Null(summary.DateOfBirth);

        var receptionist = Service(new FakeCurrentUser(Roles.Receptionist));
        var updated = await receptionist.UpdateAsync(id, new UpdatePatientDto(
            "Unknown-Caller", "Identified", "M", new DateOnly(1985, 3, 9), "0300-5550001", "Lahore"));
        Assert.NotNull(updated);
        Assert.False(updated!.IsTemporary);
        Assert.Equal("Lahore", updated.Address);
    }

    [DatabaseFact]
    public async Task Batch_summary_lookup_returns_known_ids_only()
    {
        var service = Service(new FakeCurrentUser());
        var result = await service.GetSummariesAsync(new[] { 100, 101, 100, -5 });
        Assert.Equal(2, result.Count);
        Assert.Equal("Kamil", result[100].FirstName);
        Assert.Empty(await service.GetSummariesAsync(Array.Empty<int>()));
    }

    [Fact]
    public async Task Batch_over_1000_ids_is_rejected_before_any_query()
    {
        var service = new PatientService(new ThrowingPatientRepository(), new FakeCurrentUser(), TimeProvider.System);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.GetSummariesAsync(Enumerable.Range(1, 1001).ToList()));
    }

    private sealed class ThrowingPatientRepository : IPatientRepository
    {
        public Task<PatientRecord?> GetByIdAsync(int id, CancellationToken ct = default) => throw new InvalidOperationException();
        public Task<bool> ExistsAsync(int id, CancellationToken ct = default) => throw new InvalidOperationException();
        public Task<IReadOnlyList<PatientRecord>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default) => throw new InvalidOperationException();
        public Task<(IReadOnlyList<PatientRecord> Items, int TotalCount)> SearchAsync(string? search, bool matchContact, int page, int pageSize, CancellationToken ct = default) => throw new InvalidOperationException();
        public Task<int?> CreatePermanentAsync(PatientValues values, CancellationToken ct = default) => throw new InvalidOperationException();
        public Task<int> CreateTemporaryAsync(PatientValues values, CancellationToken ct = default) => throw new InvalidOperationException();
        public Task<bool> UpdateAsync(int id, PatientValues values, CancellationToken ct = default) => throw new InvalidOperationException();
    }
}
