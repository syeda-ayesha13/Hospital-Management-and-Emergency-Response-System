namespace ERS.DTOs;

/// <summary>Shared validation patterns (compile-time constants so attributes can use them).</summary>
public static class ValidationPatterns
{
    /// <summary>Letters, spaces, apostrophe and hyphen; must start with a letter; max 50 characters.</summary>
    public const string PersonName = @"^[\p{L}](?:[\p{L}]|[ '\-]){0,49}$";

    /// <summary>Optional +, then digits, spaces or hyphens; 7 to 20 characters in total.</summary>
    public const string PhoneNumber = @"^\+?[0-9][0-9 \-]{6,19}$";

    /// <summary>Single letter M or F.</summary>
    public const string Gender = "^[MF]$";
}
