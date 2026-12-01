namespace ERS.Core.Models;

/// <summary>The five application roles (values are stored in AppUser.role and in the JWT).</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Nurse = "Nurse";
    public const string Receptionist = "Receptionist";
    public const string EmergencyCoordinator = "EmergencyCoordinator";
}
