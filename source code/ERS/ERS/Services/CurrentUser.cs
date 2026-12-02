using System.Globalization;

namespace ERS.Services;

/// <summary>Reads the logged-in user from the JWT claims of the current request.</summary>
public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public bool IsAuthenticated => _accessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public int? UserId => ReadInt(JwtClaimNames.UserId);
    public string? Role => ReadText(JwtClaimNames.Role);
    public int? DoctorId => ReadInt(JwtClaimNames.DoctorId);
    public int? NurseId => ReadInt(JwtClaimNames.NurseId);

    private string? ReadText(string claim) =>
        IsAuthenticated ? _accessor.HttpContext!.User.FindFirst(claim)?.Value : null;

    private int? ReadInt(string claim) =>
        int.TryParse(ReadText(claim), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
}
