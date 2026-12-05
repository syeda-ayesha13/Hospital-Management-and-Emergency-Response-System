using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;
using Microsoft.AspNetCore.Identity;

namespace ERS.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher<AppUser> _hasher;

    public UserService(IUserRepository users, IPasswordHasher<AppUser> hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken ct = default)
    {
        var errors = UserRules.Validate(dto);
        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }

        var username = dto.Username.Trim();

        if (dto.DoctorId is int doctorId && !await _users.DoctorExistsAsync(doctorId, ct))
        {
            throw new NotFoundException($"Doctor {doctorId} was not found.");
        }

        if (dto.NurseId is int nurseId && !await _users.NurseExistsAsync(nurseId, ct))
        {
            throw new NotFoundException($"Nurse {nurseId} was not found.");
        }

        var hash = _hasher.HashPassword(new AppUser { Username = username, Role = dto.Role }, dto.Password);
        var created = await _users.CreateAsync(username, hash, dto.Role, dto.DoctorId, dto.NurseId, ct);
        return ToResponse(created);
    }

    public async Task<IReadOnlyList<UserResponseDto>> ListAsync(CancellationToken ct = default)
    {
        var users = await _users.ListAsync(ct);
        return users.Select(ToResponse).ToList();
    }

    private static UserResponseDto ToResponse(AppUser u) =>
        new(u.UserId, u.Username, u.Role, u.DoctorId, u.NurseId, u.CreatedAt);
}
