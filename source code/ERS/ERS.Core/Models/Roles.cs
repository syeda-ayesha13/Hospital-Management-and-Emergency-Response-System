namespace ERS.Core.Models;

/// <summary>The five application roles (values are stored in AppUser.role and in the JWT).</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Nurse = "Nurse";
    public const string Receptionist = "Receptionist";
    public const string EmergencyCoordinator = "EmergencyCoordinator";

    /// <summary>All five roles, for [Authorize(Roles = ...)].</summary>
    public const string AllStaffRoles = Admin + "," + Doctor + "," + Nurse + "," + Receptionist + "," + EmergencyCoordinator;

    /// <summary>Roles that may register and update patients.</summary>
    public const string PatientWriterRoles = Admin + "," + Receptionist;

    /// <summary>Roles that may read staff shifts.</summary>
    public const string ShiftReaderRoles = Admin + "," + Doctor + "," + Nurse;
}
