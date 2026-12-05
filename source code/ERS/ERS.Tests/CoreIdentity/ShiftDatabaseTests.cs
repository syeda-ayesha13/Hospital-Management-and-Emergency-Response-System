using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;

namespace ERS.Tests.CoreIdentity;

/// <summary>Shifts and on-duty lookups against a test copy of HMERS. Each run uses its own far-future
/// day so runs do not collide with each other or with the imported 2024-2025 data.</summary>
public class ShiftDatabaseTests
{
    private const int Doctor = 1001;
    private const int Nurse = 3001;

    private static (ShiftService Shifts, StaffService Staff) Services()
    {
        var factory = TestDatabase.Factory();
        var staffRepo = new StaffRepository(factory);
        return (new ShiftService(new ShiftRepository(factory), staffRepo),
                new StaffService(staffRepo, new DepartmentService(new DepartmentRepository(factory)), new FakeCurrentUser()));
    }

    private static DateOnly UniqueDay() => new DateOnly(2100, 1, 1).AddDays(Random.Shared.Next(0, 36000));

    private static TimeOnly T(int h) => new(h, 0);

    [DatabaseFact]
    public async Task On_duty_includes_overnight_shift_that_began_the_previous_day()
    {
        var (shifts, staff) = Services();
        var day = UniqueDay();
        var night = await shifts.CreateAsync(new CreateShiftDto(Doctor, null, null, day, T(20), T(8)));
        var morning = await shifts.CreateAsync(new CreateShiftDto(Doctor, null, null, day.AddDays(1), T(8), T(12)));

        var at3am = await staff.GetOnDutyAsync(StaffType.Doctor, day.AddDays(1).ToDateTime(T(3)));
        var entry = Assert.Single(at3am, d => d.StaffId == Doctor);
        Assert.Equal(night.ShiftId, entry.ShiftId);
        Assert.Equal(day.ToDateTime(T(20)), entry.ShiftStartsAt);
        Assert.Equal(day.AddDays(1).ToDateTime(T(8)), entry.ShiftEndsAt);

        // 08:00 belongs to the morning shift only (end is exclusive)
        var at8 = await staff.GetOnDutyAsync(StaffType.Doctor, day.AddDays(1).ToDateTime(T(8)));
        Assert.Equal(morning.ShiftId, Assert.Single(at8, d => d.StaffId == Doctor).ShiftId);

        // department filter and staff type are respected
        Assert.Contains(await staff.GetOnDutyAsync(StaffType.Doctor, day.AddDays(1).ToDateTime(T(3)), 101), d => d.StaffId == Doctor);
        Assert.DoesNotContain(await staff.GetOnDutyAsync(StaffType.Doctor, day.AddDays(1).ToDateTime(T(3)), 102), d => d.StaffId == Doctor);
        Assert.DoesNotContain(await staff.GetOnDutyAsync(StaffType.Nurse, day.AddDays(1).ToDateTime(T(3))), d => d.StaffId == Doctor);
    }

    [DatabaseFact]
    public async Task Overlapping_shift_is_409_and_unknown_staff_is_404()
    {
        var (shifts, _) = Services();
        var day = UniqueDay();
        await shifts.CreateAsync(new CreateShiftDto(null, Nurse, null, day, T(22), T(6)));
        await Assert.ThrowsAsync<ConflictException>(() =>
            shifts.CreateAsync(new CreateShiftDto(null, Nurse, null, day.AddDays(1), T(5), T(9))));
        await shifts.CreateAsync(new CreateShiftDto(null, Nurse, null, day.AddDays(1), T(6), T(9)));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            shifts.CreateAsync(new CreateShiftDto(null, 1, null, day, T(8), T(9))));
    }

    [DatabaseFact]
    public async Task Imported_shifts_have_no_overlaps_and_known_on_duty_example()
    {
        var (shifts, staff) = Services();
        var all = (await shifts.SearchAsync(new ShiftQuery())).Where(s => s.ShiftDate.Year < 2030).ToList();
        Assert.Equal(2058, all.Count);
        Assert.Equal(630, all.Count(s => s.EndsNextDay));

        foreach (var person in all.GroupBy(s => (s.StaffType, s.StaffId)))
        {
            var list = person.Select(s => ShiftTimes.Interval(s.ShiftDate, s.ShiftStart, s.ShiftEnd)).OrderBy(i => i.Start).ToList();
            for (var i = 1; i < list.Count; i++)
            {
                Assert.False(ShiftTimes.Overlap(list[i - 1], list[i]), $"{person.Key} has overlapping shifts");
            }
        }

        // imported shift 70001: doctor 1147 on 2024-07-01 08:00-12:00
        var onDuty = await staff.GetOnDutyAsync(StaffType.Doctor, new DateTime(2024, 7, 1, 9, 0, 0));
        Assert.Contains(onDuty, d => d.ShiftId == 70001 && d.StaffId == 1147);
    }
}
