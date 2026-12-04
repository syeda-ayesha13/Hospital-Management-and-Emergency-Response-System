using ERS.DTOs;

namespace ERS.Services;

public interface IAuthService
{
    /// <summary>Checks the credentials and returns a token. Throws UnauthorizedException with the SAME
    /// message for an unknown user and for a wrong password.</summary>
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
}
