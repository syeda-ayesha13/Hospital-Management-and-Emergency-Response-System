using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;

namespace ERS.Services;

public sealed class PatientService : IPatientService
{
    public const int MaxBatchSize = 1000;

    private readonly IPatientRepository _patients;
    private readonly ICurrentUser _user;
    private readonly TimeProvider _clock;

    public PatientService(IPatientRepository patients, ICurrentUser user, TimeProvider clock)
    {
        _patients = patients;
        _user = user;
        _clock = clock;
    }

    // Hospital local time, like the dataset (no UTC conversion).
    private DateOnly Today => DateOnly.FromDateTime(_clock.GetLocalNow().DateTime);

    private PatientViewKind View => PatientView.For(_user.IsAuthenticated, _user.Role);

    public async Task<PatientResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var row = await _patients.GetByIdAsync(id, ct);
        return row is null ? null : PatientView.Apply(row, View, Today);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) => _patients.ExistsAsync(id, ct);

    public async Task<int> CreateTemporaryAsync(CreateTemporaryPatientDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var values = PatientRules.ValidateTemporary(dto);
        return await _patients.CreateTemporaryAsync(values, ct);
    }

    public async Task<PatientSummary?> GetSummaryAsync(int id, CancellationToken ct = default)
    {
        var row = await _patients.GetByIdAsync(id, ct);
        return row is null ? null : ToSummary(row);
    }

    public async Task<IReadOnlyDictionary<int, PatientSummary>> GetSummariesAsync(
        IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var distinct = ids.Distinct().ToList();
        if (distinct.Count > MaxBatchSize)
        {
            throw new ArgumentOutOfRangeException(nameof(ids), $"At most {MaxBatchSize} distinct IDs per call.");
        }

        var rows = await _patients.GetManyAsync(distinct, ct);
        return rows.ToDictionary(r => r.PatientId, ToSummary);
    }

    public async Task<PagedResult<PatientResponseDto>> SearchAsync(PatientQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var errors = new ErrorBag();
        if (query.Page < 1) errors.Add("page", "page must be 1 or more.");
        if (query.PageSize is < 1 or > 100) errors.Add("pageSize", "pageSize must be between 1 and 100.");
        if (query.Search is { Length: > 100 }) errors.Add("search", "search must be at most 100 characters.");
        errors.ThrowIfAny();

        var view = View;
        var (rows, total) = await _patients.SearchAsync(
            query.Search, PatientView.CanSeeContact(view), query.Page, query.PageSize, ct);
        var today = Today;
        var items = rows.Select(r => PatientView.Apply(r, view, today)).ToList();
        return new PagedResult<PatientResponseDto>(items, total, query.Page, query.PageSize);
    }

    public async Task<PatientResponseDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var values = PatientRules.ValidateComplete(
            dto.FirstName, dto.LastName, dto.Gender, dto.DateOfBirth, dto.ContactNo, dto.Address, Today);

        var id = await _patients.CreatePermanentAsync(values, ct)
                 ?? throw new ConflictException(
                     "A patient with the same first name, last name, date of birth and contact number already exists.");

        return await GetByIdAsync(id, ct)
               ?? throw new InvalidOperationException($"Patient {id} was created but could not be read back.");
    }

    public async Task<PatientResponseDto?> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var values = PatientRules.ValidateComplete(
            dto.FirstName, dto.LastName, dto.Gender, dto.DateOfBirth, dto.ContactNo, dto.Address, Today);

        if (!await _patients.UpdateAsync(id, values, ct))
        {
            return null;
        }

        return await GetByIdAsync(id, ct);
    }

    private static PatientSummary ToSummary(PatientRecord r) =>
        new(r.PatientId, r.IsTemporary, r.FirstName, r.LastName, r.Gender, r.DateOfBirth);
}
