namespace ERS.DTOs;

/// <summary>Never contains the password or the hash.</summary>
public sealed record UserResponseDto(int UserId, string Username, string Role, int? DoctorId, int? NurseId, DateTime CreatedAt);
