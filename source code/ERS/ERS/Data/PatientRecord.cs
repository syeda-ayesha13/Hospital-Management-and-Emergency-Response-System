namespace ERS.Data;

/// <summary>A full row of dbo.Patients. Internal to the Core &amp; Identity module: the service turns it
/// into the role-filtered <c>PatientResponseDto</c> before anything leaves the module.</summary>
public sealed record PatientRecord(
    int PatientId,
    bool IsTemporary,
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? ContactNo,
    string? Address);

/// <summary>Values written to dbo.Patients (already validated and trimmed).</summary>
public sealed record PatientValues(
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? ContactNo,
    string? Address);
