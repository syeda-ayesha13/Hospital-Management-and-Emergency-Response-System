using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;

namespace ERS.Tests.CoreIdentity;

public class PatientRulesTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);

    [Fact]
    public void Complete_record_is_trimmed_and_accepted()
    {
        var v = PatientRules.ValidateComplete(" Ali ", "Khan", "M", new DateOnly(1990, 1, 1), " +92 300 1234567 ", " Lahore ", Today);
        Assert.Equal("Ali", v.FirstName);
        Assert.Equal("+92 300 1234567", v.ContactNo);
        Assert.Equal("Lahore", v.Address);
    }

    [Theory]
    [InlineData(null, "Khan", "M", "0300-1234567", "Lahore", "firstName")]
    [InlineData("Ali", "Kh4n", "M", "0300-1234567", "Lahore", "lastName")]
    [InlineData("Ali", "Khan", "X", "0300-1234567", "Lahore", "gender")]
    [InlineData("Ali", "Khan", "M", "12", "Lahore", "contactNo")]
    [InlineData("Ali", "Khan", "M", "0300-1234567", "  ", "address")]
    public void Invalid_field_is_reported(string? f, string? l, string? g, string? c, string? a, string field)
    {
        var ex = Assert.Throws<ValidationFailedException>(() =>
            PatientRules.ValidateComplete(f, l, g, new DateOnly(1990, 1, 1), c, a, Today));
        Assert.Contains(field, ex.Errors.Keys);
    }

    [Fact]
    public void Date_of_birth_in_future_or_over_120_years_is_rejected()
    {
        Assert.Throws<ValidationFailedException>(() =>
            PatientRules.ValidateComplete("A", "B", "M", Today.AddDays(1), "0300-1234567", "x", Today));
        Assert.Throws<ValidationFailedException>(() =>
            PatientRules.ValidateComplete("A", "B", "M", Today.AddYears(-120).AddDays(-1), "0300-1234567", "x", Today));
        PatientRules.ValidateComplete("A", "B", "M", Today.AddYears(-120), "0300-1234567", "x", Today);
    }

    [Fact]
    public void Temporary_blanks_become_null_and_nothing_is_invented()
    {
        var v = PatientRules.ValidateTemporary(new CreateTemporaryPatientDto("  ", null, "", " "));
        Assert.Null(v.FirstName);
        Assert.Null(v.LastName);
        Assert.Null(v.Gender);
        Assert.Null(v.ContactNo);
        Assert.Null(v.DateOfBirth);
        Assert.Null(v.Address);
    }

    [Fact]
    public void Temporary_provided_fields_must_still_be_valid()
    {
        var ex = Assert.Throws<ValidationFailedException>(() =>
            PatientRules.ValidateTemporary(new CreateTemporaryPatientDto(Gender: "Z", ContactNo: "abc")));
        Assert.Contains("gender", ex.Errors.Keys);
        Assert.Contains("contactNo", ex.Errors.Keys);
    }

    [Theory]
    [InlineData(1990, 12, 3, 36)]
    [InlineData(1990, 12, 4, 35)]
    [InlineData(2026, 12, 3, 0)]
    public void Age_counts_whole_years(int y, int m, int d, int expected) =>
        Assert.Equal(expected, PatientRules.AgeOn(new DateOnly(y, m, d), Today));
}
