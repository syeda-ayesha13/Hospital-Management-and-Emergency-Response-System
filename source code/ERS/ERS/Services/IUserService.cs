using ERS.DTOs;

namespace ERS.Services;

public interface IUserService
{
    /// <summary>Creates a login. Throws ValidationFailedException (400), NotFoundException when the linked
    /// doctor/nurse does not exist (404) or ConflictException for a duplicate (409).</summary>
    Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken ct = default);

    Task<IReadOnlyList<UserResponseDto>> ListAsync(CancellationToken ct = default);
}
