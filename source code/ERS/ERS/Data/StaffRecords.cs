using ERS.Core.Models;

namespace ERS.Data;

/// <summary>One doctor, nurse or helper with the department name. Internal to the module.
/// SurgeonType and OfficeNo are only filled for doctors.</summary>
public sealed record StaffRecord(
    StaffType StaffType,
    int StaffId,
    int DepartmentId,
    string DepartmentName,
    string FirstName,
    string LastName,
    string Gender,
    string ContactNo,
    string? SurgeonType,
    int? OfficeNo);

/// <summary>A shift joined with its staff member (for on-duty lookups).</summary>
public sealed record StaffShiftRecord(
    int ShiftId,
    StaffType StaffType,
    int StaffId,
    string FirstName,
    string LastName,
    int DepartmentId,
    DateOnly ShiftDate,
    TimeOnly ShiftStart,
    TimeOnly ShiftEnd);

/// <summary>Table and key column of each staff type. Fixed values only, never user input.</summary>
internal static class StaffTables
{
    public static (string Table, string IdColumn) For(StaffType type) => type switch
    {
        StaffType.Doctor => ("dbo.Doctor", "doct_Id"),
        StaffType.Nurse => ("dbo.Nurse", "nurse_Id"),
        StaffType.Helper => ("dbo.Helpers", "helper_Id"),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown staff type.")
    };
}
