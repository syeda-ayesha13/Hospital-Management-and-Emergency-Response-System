using System.Text.Json.Serialization;

namespace ERS.DTOs;

/// <summary>
/// Role-filtered API view of a patient. Members the viewer may not see are null and are
/// omitted from the JSON. A member omitted because it is unknown (temporary patient) looks
/// the same, so clients must not treat omission as meaning either.
///   Full         (Admin, Receptionist, Doctor): everything
///   Clinical     (Nurse): no ContactNo, no Address
///   Coordination (EmergencyCoordinator): no Address, no DateOfBirth (Age is shown)
///   Basic        (no authenticated user): only PatientId and IsTemporary
/// </summary>
public sealed record PatientResponseDto(
    int PatientId,
    bool IsTemporary,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? FirstName,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? LastName,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Gender,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? DateOfBirth,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Age,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ContactNo,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Address);
