namespace ERS.Services;

/// <summary>Claim names inside the JWT (fixed by contract v2).</summary>
public static class JwtClaimNames
{
    public const string UserId = "userId";
    public const string Username = "username";
    public const string Role = "role";
    public const string DoctorId = "doctorId";
    public const string NurseId = "nurseId";
}
