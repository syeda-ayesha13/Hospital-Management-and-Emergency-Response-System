
using System.Reflection;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ERS.Data;

/// <summary>
//— Full database row for dbo.Patients.
//— Used internally by the data and identity modules.
//</summary>
public sealed record PatientRecord(
    int PatientId,
    bool IsTemporary,
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? ContactNo,
    string? Address);

/// <summary>Validated values written to dbo.Patients.</summary>
public sealed record PatientValues(
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? ContactNo,
    string? Address);
