using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;
using Microsoft.AspNetCore.Identity;

namespace ERS.Services;

public sealed class AuthService : IAuthService
{
    private const string InvalidLogin = "Invalid username or password.";

    private readonly IUserRepository _users;
    private readonly IPasswordHasher<AppUser> _hasher;
    private readonly IJwtTokenService _tokens;

    // Verified against when the username does not exist, so an unknown user takes as long as a wrong
    // password. Built once for the whole application (hashing is deliberately slow).
    private static readonly AppUser DummyUser = new();
    private static readonly string DummyHash =
        new PasswordHasher<AppUser>().HashPassword(DummyUser, "not-a-real-password-1");

    public AuthService(IUserRepository users, IPasswordHasher<AppUser> hasher, IJwtTokenService tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        var user = await _users.GetByUsernameAsync(request.Username.Trim(), ct);
        if (user is null)
        {
            _hasher.VerifyHashedPassword(DummyUser, DummyHash, request.Password);
            throw new UnauthorizedException(InvalidLogin);
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException(InvalidLogin);
        }

        var token = _tokens.CreateToken(user);
        return new LoginResponseDto(
            token.Token,
            token.ExpiresAt,
            new AuthUserDto(user.UserId, user.Username, user.Role, user.DoctorId, user.NurseId));
    }
}
