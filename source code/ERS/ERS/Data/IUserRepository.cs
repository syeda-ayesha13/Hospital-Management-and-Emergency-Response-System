using ERS.Core.Models;

namespace ERS.Data;

/// <summary>Database access for dbo.AppUser. Only the Core &amp; Identity module uses it.</summary>
public interface IUserRepository
{
    /// <summary>Case-insensitive lookup (the column uses a case-insensitive collation).</summary>
    Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default);

    Task<IReadOnlyList<AppUser>> ListAsync(CancellationToken ct = default);

    /// <summary>Inserts the user. Throws ConflictException when the username is taken or the
    /// doctor/nurse already has a login.</summary>
    Task<AppUser> CreateAsync(string username, string passwordHash, string role,
                              int? doctorId, int? nurseId, CancellationToken ct = default);

    Task<bool> AnyAdminAsync(CancellationToken ct = default);

    // Used only to validate staff links when an account is created.
    Task<bool> DoctorExistsAsync(int id, CancellationToken ct = default);
    Task<bool> NurseExistsAsync(int id, CancellationToken ct = default);
}
