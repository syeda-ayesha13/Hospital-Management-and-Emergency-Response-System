namespace ERS.Core.Models;

/// <summary>A login account (row of dbo.AppUser). Internal: it carries the password hash,
/// so it is never returned from a controller.</summary>
public sealed class AppUser
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string PasswordHash { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public int? DoctorId { get; init; }
    public int? NurseId { get; init; }
    public DateTime CreatedAt { get; init; }
}
