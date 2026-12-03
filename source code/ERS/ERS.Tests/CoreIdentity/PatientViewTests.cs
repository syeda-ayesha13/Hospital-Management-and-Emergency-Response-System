using ERS.Core.Models;
using ERS.Data;
using ERS.Services;

namespace ERS.Tests.CoreIdentity;

public class PatientViewTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);
    private static readonly PatientRecord Row =
        new(100, false, "Kamil", "Shah", "M", new DateOnly(1951, 7, 14), "927860219572", "Faisalabad");

    [Theory]
    [InlineData(Roles.Admin, PatientViewKind.Full)]
    [InlineData(Roles.Receptionist, PatientViewKind.Full)]
    [InlineData(Roles.Doctor, PatientViewKind.Full)]
    [InlineData(Roles.Nurse, PatientViewKind.Clinical)]
    [InlineData(Roles.EmergencyCoordinator, PatientViewKind.Coordination)]
    [InlineData("SomethingElse", PatientViewKind.Basic)]
    public void Role_maps_to_view(string role, PatientViewKind expected) =>
        Assert.Equal(expected, PatientView.For(true, role));

    [Fact]
    public void No_user_gets_basic_view()
    {
        Assert.Equal(PatientViewKind.Basic, PatientView.For(false, null));
        var dto = PatientView.Apply(Row, PatientViewKind.Basic, Today);
        Assert.Equal(100, dto.PatientId);
        Assert.Null(dto.FirstName);
        Assert.Null(dto.Age);
        Assert.Null(dto.ContactNo);
    }

    [Fact]
    public void Clinical_hides_contact_and_address()
    {
        var dto = PatientView.Apply(Row, PatientViewKind.Clinical, Today);
        Assert.Null(dto.ContactNo);
        Assert.Null(dto.Address);
        Assert.NotNull(dto.DateOfBirth);
        Assert.Equal(75, dto.Age);
    }

    [Fact]
    public void Coordination_hides_address_and_date_of_birth_but_shows_age_and_contact()
    {
        var dto = PatientView.Apply(Row, PatientViewKind.Coordination, Today);
        Assert.Null(dto.Address);
        Assert.Null(dto.DateOfBirth);
        Assert.Equal(75, dto.Age);
        Assert.Equal("927860219572", dto.ContactNo);
    }

    [Fact]
    public void Contact_search_only_for_views_that_show_contact()
    {
        Assert.True(PatientView.CanSeeContact(PatientViewKind.Full));
        Assert.True(PatientView.CanSeeContact(PatientViewKind.Coordination));
        Assert.False(PatientView.CanSeeContact(PatientViewKind.Clinical));
        Assert.False(PatientView.CanSeeContact(PatientViewKind.Basic));
    }
}
