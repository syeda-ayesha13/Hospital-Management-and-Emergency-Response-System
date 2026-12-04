namespace ERS.DTOs;

public static class ValidationPatterns
{
    public const string PersonName = @"^[\p{L}](?:[\p{L}]|[ '\-]){0,49}$";

    public const string PhoneNumber = @"^\+?[0-9][0-9 \-]{6,19}$";

    public const string Gender = "^[MF]$";
}