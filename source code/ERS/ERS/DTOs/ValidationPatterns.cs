
namespace ERS.DTOs;

/// <summary>
/// Shared validation patterns used by data annotations.
/// </summary>
public static class ValidationPatterns
{
    /// <summary>
    /// Starts with a letter; allows letters, spaces, apostrophes and hyphens.
    /// Maximum length: 50 characters.
    /// </summary>
    public const string PersonName =
        @"^[\p{L}](?:[\p{L}]|[ '-]){0,49}$";

    /// <summary>
    /// Optional plus sign, followed by a digit and 6 to 19 digits, spaces or hyphens.
    /// </summary>
    public const string PhoneNumber =
        @"^\+?[0-9][0-9 -]{6,19}$";

    /// <summary>Accepts M or F.</summary>
    public const string Gender = "^[MF]$";
}
