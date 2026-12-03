using System.ComponentModel.DataAnnotations;

namespace ERS.DTOs;

public sealed record LoginRequestDto(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(100, MinimumLength = 8)] string Password);
