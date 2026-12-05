namespace ERS.Core.Models;

/// <summary>
/// INTERNAL lookup shape for other modules (not role-filtered, never returned from a controller).
/// No contact number and no office number.
/// </summary>
/// <param name="DoctorId">Doctor ID.</param>
/// <param name="DepartmentId">Department the doctor belongs to.</param>
/// <param name="DepartmentName">Department name.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
/// <param name="SurgeonType">Null when the doctor is not a surgeon.</param>
public sealed record DoctorSummary(
    int DoctorId,
    int DepartmentId,
    string DepartmentName,
    string FirstName,
    string LastName,
    string? SurgeonType)
{
    /// <summary>True when the doctor is a surgeon (SurgeonType is set).</summary>
    public bool IsSurgeon => SurgeonType is not null;
}
