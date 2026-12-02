using System.Text;

namespace ERS.Services;

/// <summary>Bound from the "Jwt" configuration section. The signing key comes from user-secrets or an
/// environment variable and is never committed.</summary>
public sealed class JwtOptions
{
    public string Issuer { get; set; } = "ERS";
    public string Audience { get; set; } = "ERS.Clients";
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;

    /// <summary>Fails fast, with a message that says how to fix it.</summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Key) || Encoding.UTF8.GetByteCount(Key) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key is missing or shorter than 32 characters. Set it with " +
                "'dotnet user-secrets set \"Jwt:Key\" \"<random value>\"' (see docs/core-identity-setup.md).");
        }

        if (ExpiryMinutes is < 1 or > 1440)
        {
            throw new InvalidOperationException("Jwt:ExpiryMinutes must be between 1 and 1440.");
        }
    }
}
