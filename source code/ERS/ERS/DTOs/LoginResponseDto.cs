namespace ERS.DTOs;

/// <summary>ExpiresAt is UTC (JWT standard).</summary>
public sealed record LoginResponseDto(string Token, DateTime ExpiresAt, AuthUserDto User);
