using System.Text.RegularExpressions;
using ERS.Core.Models;
using ERS.DTOs;

namespace ERS.Services;

/// <summary>Password rules: 8 to 100 characters with at least one letter and one digit.</summary>
public static class PasswordPolicy
{
    /// <summary>Returns an error message, or null when the password is acceptable.</summary>
    public static string? Check(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            return "Password must be at least 8 characters.";
        }

        if (password.Length > 100)
        {
            return "Password must be at most 100 characters.";
        }

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            return "Password must contain at least one letter and one digit.";
        }

        return null;
    }
}

/// <summary>Pure validation for account creation (no database): easy to unit-test.</summary>
public static class UserRules
{
    public static readonly string[] AllRoles =
    {
        Roles.Admin, Roles.Doctor, Roles.Nurse, Roles.Receptionist, Roles.EmergencyCoordinator
    };

    private static readonly Regex UsernamePattern = new(@"^[A-Za-z0-9._\-]+$", RegexOptions.Compiled);

    /// <summary>Returns field name -> messages. Empty means valid. Field names are camelCase.</summary>
    public static Dictionary<string, string[]> Validate(CreateUserDto dto)
    {
        var errors = new Dictionary<string, List<string>>();

        void Add(string field, string message)
        {
            if (!errors.TryGetValue(field, out var list))
            {
                list = new List<string>();
                errors[field] = list;
            }

            list.Add(message);
        }

        var username = dto.Username?.Trim() ?? string.Empty;
        if (username.Length is < 3 or > 50)
        {
            Add("username", "Username must be 3 to 50 characters.");
        }
        else if (!UsernamePattern.IsMatch(username))
        {
            Add("username", "Username may contain only letters, digits, '.', '_' and '-'.");
        }

        var passwordError = PasswordPolicy.Check(dto.Password);
        if (passwordError is not null)
        {
            Add("password", passwordError);
        }

        if (!AllRoles.Contains(dto.Role))
        {
            Add("role", $"Role must be one of: {string.Join(", ", AllRoles)}.");
        }
        else
        {
            switch (dto.Role)
            {
                case Roles.Doctor:
                    if (dto.DoctorId is null) Add("doctorId", "doctorId is required for a Doctor account.");
                    if (dto.NurseId is not null) Add("nurseId", "nurseId must not be set for a Doctor account.");
                    break;
                case Roles.Nurse:
                    if (dto.NurseId is null) Add("nurseId", "nurseId is required for a Nurse account.");
                    if (dto.DoctorId is not null) Add("doctorId", "doctorId must not be set for a Nurse account.");
                    break;
                default:
                    if (dto.DoctorId is not null) Add("doctorId", $"doctorId must not be set for a {dto.Role} account.");
                    if (dto.NurseId is not null) Add("nurseId", $"nurseId must not be set for a {dto.Role} account.");
                    break;
            }
        }

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }
}
