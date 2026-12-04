namespace ERS.Data;

public sealed record PatientRecord(
    int PatientId,
    bool IsTemporary,
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? ContactNo,
    string? Address
);

public sealed record PatientValues(
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? ContactNo,
    string? Address
);