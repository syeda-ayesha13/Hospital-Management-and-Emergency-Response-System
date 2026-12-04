using System.Text.RegularExpressions;
using ERS.Data;
using ERS.DTOs;

namespace ERS.Services;

/// <summary>
/// Patient validation (contract section 3.2), without any database access so it is easy to test.
/// The same rules are used for create and update; for temporary patients only the provided fields
/// are checked. Values are trimmed and blank strings become null.
/// </summary>
public static class PatientRules
{
    public const int MaxAgeYears = 120;

    private static readonly Regex Name = new(ValidationPatterns.PersonName, RegexOptions.Compiled);
    private static readonly Regex Phone = new(ValidationPatterns.PhoneNumber, RegexOptions.Compiled);
    private static readonly Regex GenderPattern = new(ValidationPatterns.Gender, RegexOptions.Compiled);

    /// <summary>Validates a complete (permanent) record. Returns trimmed values, or throws ValidationFailedException.</summary>
    public static PatientValues ValidateComplete(
        string? firstName, string? lastName, string? gender, DateOnly? dateOfBirth,
        string? contactNo, string? address, DateOnly today)
    {
        var errors = new ErrorBag();
        var values = new PatientValues(
            CheckName(errors, "firstName", firstName, required: true),
            CheckName(errors, "lastName", lastName, required: true),
            CheckGender(errors, gender, required: true),
            CheckDateOfBirth(errors, dateOfBirth, today, required: true),
            CheckPhone(errors, contactNo, required: true),
            CheckAddress(errors, address, required: true));
        errors.ThrowIfAny();
        return values;
    }

    /// <summary>Validates a temporary record: every field optional, provided ones must be valid.</summary>
    public static PatientValues ValidateTemporary(CreateTemporaryPatientDto dto)
    {
        var errors = new ErrorBag();
        var values = new PatientValues(
            CheckName(errors, "firstName", dto.FirstName, required: false),
            CheckName(errors, "lastName", dto.LastName, required: false),
            CheckGender(errors, dto.Gender, required: false),
            null,
            CheckPhone(errors, dto.ContactNo, required: false),
            null);
        errors.ThrowIfAny();
        return values;
    }

    /// <summary>Whole years between the date of birth and today (hospital local date).</summary>
    public static int AgeOn(DateOnly dateOfBirth, DateOnly today)
    {
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return Math.Max(age, 0);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? CheckName(ErrorBag errors, string field, string? value, bool required)
    {
        var v = Clean(value);
        if (v is null)
        {
            if (required) errors.Add(field, $"{field} is required.");
        }
        else if (v.Length > 50 || !Name.IsMatch(v))
        {
            errors.Add(field, $"{field} must be 1-50 characters: letters, spaces, apostrophe and hyphen, starting with a letter.");
        }

        return v;
    }

    private static string? CheckGender(ErrorBag errors, string? value, bool required)
    {
        var v = Clean(value);
        if (v is null)
        {
            if (required) errors.Add("gender", "gender is required.");
        }
        else if (!GenderPattern.IsMatch(v))
        {
            errors.Add("gender", "gender must be M or F.");
        }

        return v;
    }

    private static DateOnly? CheckDateOfBirth(ErrorBag errors, DateOnly? value, DateOnly today, bool required)
    {
        if (value is null)
        {
            if (required) errors.Add("dateOfBirth", "dateOfBirth is required.");
        }
        else if (value > today)
        {
            errors.Add("dateOfBirth", "dateOfBirth cannot be in the future.");
        }
        else if (value < today.AddYears(-MaxAgeYears))
        {
            errors.Add("dateOfBirth", $"dateOfBirth cannot be more than {MaxAgeYears} years ago.");
        }

        return value;
    }

    private static string? CheckPhone(ErrorBag errors, string? value, bool required)
    {
        var v = Clean(value);
        if (v is null)
        {
            if (required) errors.Add("contactNo", "contactNo is required.");
        }
        else if (!Phone.IsMatch(v))
        {
            errors.Add("contactNo", "contactNo must be 7-20 characters: digits, spaces or hyphens, optionally starting with +.");
        }

        return v;
    }

    private static string? CheckAddress(ErrorBag errors, string? value, bool required)
    {
        var v = Clean(value);
        if (v is null)
        {
            if (required) errors.Add("address", "address is required.");
        }
        else if (v.Length > 200)
        {
            errors.Add("address", "address must be at most 200 characters.");
        }

        return v;
    }
}
