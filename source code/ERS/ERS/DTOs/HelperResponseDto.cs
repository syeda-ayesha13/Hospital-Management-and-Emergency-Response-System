using System.Text.Json.Serialization;

namespace ERS.DTOs;

/// <summary>ContactNo is returned only to Admin and EmergencyCoordinator, otherwise it is omitted.</summary>
public sealed record HelperResponseDto(
    int HelperId,
    int DepartmentId,
    string DepartmentName,
    string FirstName,
    string LastName,
    string Gender,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ContactNo);
