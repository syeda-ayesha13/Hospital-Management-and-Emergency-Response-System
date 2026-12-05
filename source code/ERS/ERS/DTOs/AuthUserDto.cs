namespace ERS.DTOs;

public sealed record AuthUserDto(int UserId, string Username, string Role, int? DoctorId, int? NurseId);
