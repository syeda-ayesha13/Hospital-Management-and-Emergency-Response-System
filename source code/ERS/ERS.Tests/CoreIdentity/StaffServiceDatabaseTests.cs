using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;

namespace ERS.Tests.CoreIdentity;

/// <summary>Shared staff lookups against a test copy of HMERS (read-only).</summary>
public class StaffServiceDatabaseTests
{
    private const int NonSurgeonDoctor = 1001;   // imported data: surgeon_Type IS NULL
    private const int SurgeonDoctor = 1147;      // imported data: first doctor with a surgeon_Type

    private static StaffService Service(ICurrentUser? user = null)
    {
        var factory = TestDatabase.Factory();
        return new StaffService(new StaffRepository(factory),
            new DepartmentService(new DepartmentRepository(factory)), user ?? new FakeCurrentUser());
    }

    [DatabaseFact]
    public async Task Existence_lookups()
    {
        var s = Service();
        Assert.True(await s.DoctorExistsAsync(NonSurgeonDoctor));
        Assert.False(await s.DoctorExistsAsync(1));
        Assert.True(await s.NurseExistsAsync(3001));
        Assert.False(await s.NurseExistsAsync(1));
        Assert.True(await s.HelperExistsAsync(8001));
        Assert.False(await s.HelperExistsAsync(1));
    }

    [DatabaseFact]
    public async Task IsSurgeon_is_false_for_non_surgeons_and_unknown_doctors()
    {
        var s = Service();
        Assert.True(await s.IsSurgeonAsync(SurgeonDoctor));
        Assert.False(await s.IsSurgeonAsync(NonSurgeonDoctor));
        Assert.False(await s.IsSurgeonAsync(1));
    }

    [DatabaseFact]
    public async Task Doctor_summary_and_batch_lookup()
    {
        var s = Service();
        var one = await s.GetDoctorSummaryAsync(NonSurgeonDoctor);
        Assert.Equal("Cardiology", one!.DepartmentName);
        Assert.False(one.IsSurgeon);
        Assert.Null(await s.GetDoctorSummaryAsync(1));

        var many = await s.GetDoctorSummariesAsync(new[] { NonSurgeonDoctor, SurgeonDoctor, NonSurgeonDoctor, 1 });
        Assert.Equal(2, many.Count);
        Assert.True(many[SurgeonDoctor].IsSurgeon);
        Assert.Empty(await s.GetDoctorSummariesAsync(Array.Empty<int>()));
    }

    [Fact]
    public async Task Batch_over_1000_doctor_ids_is_rejected()
    {
        var s = new StaffService(null!, null!, new FakeCurrentUser());
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            s.GetDoctorSummariesAsync(Enumerable.Range(1, 1001).ToList()));
    }

    [DatabaseFact]
    public async Task Unknown_department_filter_is_404()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Service().GetNursesAsync(new StaffQuery(DepartmentId: 9999)));
    }

    [Theory]
    [InlineData(Roles.Admin, true)]
    [InlineData(Roles.EmergencyCoordinator, true)]
    [InlineData(Roles.Doctor, false)]
    [InlineData(Roles.Nurse, false)]
    [InlineData(Roles.Receptionist, false)]
    [InlineData(null, false)]
    public void Staff_contact_visibility(string? role, bool expected) =>
        Assert.Equal(expected, StaffService.CanSeeStaffContact(new FakeCurrentUser(role)));
}
