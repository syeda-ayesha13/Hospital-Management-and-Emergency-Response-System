namespace ERS.Core.Models;

/// <summary>
/// INTERNAL lookup shape for other modules. It is NOT role-filtered and must never be
/// returned from a controller. It deliberately has no contact number and no address:
/// modules that need those go through <c>IPatientService.GetByIdAsync</c>, which applies
/// the role-based view of the logged-in user.
/// </summary>
/// <param name="PatientId">Patient ID.</param>
/// <param name="IsTemporary">True for patients created from the public emergency form.</param>
/// <param name="FirstName">Null when unknown (temporary patients).</param>
/// <param name="LastName">Null when unknown (temporary patients).</param>
/// <param name="Gender">"M" or "F"; null when unknown.</param>
/// <param name="DateOfBirth">Null when unknown.</param>
public sealed record PatientSummary(
    int PatientId,
    bool IsTemporary,
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth);
