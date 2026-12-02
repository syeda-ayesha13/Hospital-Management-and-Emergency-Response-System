using ERS.Core.Models;

namespace ERS.Services;

/// <summary>A signed token and the moment it expires (UTC).</summary>
public sealed record JwtTokenResult(string Token, DateTime ExpiresAt);

public interface IJwtTokenService
{
    /// <summary>Creates a signed token with the claims userId, username, role and, when linked, doctorId / nurseId.</summary>
    JwtTokenResult CreateToken(AppUser user);
}
