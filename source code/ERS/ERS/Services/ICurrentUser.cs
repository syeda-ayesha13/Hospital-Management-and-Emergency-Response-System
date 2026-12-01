namespace ERS.Services;

/// <summary>
/// The logged-in user of the current HTTP request, read from the JWT claims. Registered as scoped.
/// For calls that have no logged-in user (the public emergency form) <see cref="IsAuthenticated"/>
/// is false and every other member is null.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>AppUser.user_Id, or null when not authenticated.</summary>
    int? UserId { get; }

    /// <summary>One of <c>ERS.Core.Models.Roles</c>, or null when not authenticated.</summary>
    string? Role { get; }

    /// <summary>Doctor ID of a Doctor account, otherwise null.</summary>
    int? DoctorId { get; }

    /// <summary>Nurse ID of a Nurse account, otherwise null.</summary>
    int? NurseId { get; }
}
