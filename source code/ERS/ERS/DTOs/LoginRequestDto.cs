using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

public sealed record LoginRequestDto(
    [property: Required, StringLength(50, MinimumLength = 3)] string Username,
    [property: Required, StringLength(100, MinimumLength = 8)] string Password);
