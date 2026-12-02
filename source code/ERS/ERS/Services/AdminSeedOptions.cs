namespace ERS.Services;

/// <summary>Bound from the "Seed" section. Both values come from user-secrets or environment
/// variables, never from a committed file.</summary>
public sealed class AdminSeedOptions
{
    public string? AdminUsername { get; set; }
    public string? AdminPassword { get; set; }
}
