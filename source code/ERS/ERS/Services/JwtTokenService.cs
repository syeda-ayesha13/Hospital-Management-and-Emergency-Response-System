using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ERS.Core.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ERS.Services;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _clock;
    private readonly SigningCredentials _credentials;

    public JwtTokenService(IOptions<JwtOptions> options, TimeProvider clock)
    {
        _options = options.Value;
        _options.Validate();
        _clock = clock;
        _credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
            SecurityAlgorithms.HmacSha256);
    }

    public JwtTokenResult CreateToken(AppUser user)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(_options.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtClaimNames.UserId, user.UserId.ToString(CultureInfo.InvariantCulture)),
            new(JwtClaimNames.Username, user.Username),
            new(JwtClaimNames.Role, user.Role)
        };
        if (user.DoctorId is int doctorId)
        {
            claims.Add(new Claim(JwtClaimNames.DoctorId, doctorId.ToString(CultureInfo.InvariantCulture)));
        }

        if (user.NurseId is int nurseId)
        {
            claims.Add(new Claim(JwtClaimNames.NurseId, nurseId.ToString(CultureInfo.InvariantCulture)));
        }

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: _credentials);

        return new JwtTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
