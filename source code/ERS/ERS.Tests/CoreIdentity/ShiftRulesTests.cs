using ERS.Core.Models;
using ERS.DTOs;
using ERS.Middleware;
using ERS.Services;

namespace ERS.Tests.CoreIdentity;

public class ShiftRulesTests
{
    private static readonly DateOnly Day = new(2025, 3, 10);
    private static TimeOnly T(int h, int m = 0) => new(h, m);

    [Fact]
    public void Day_shift_ends_same_day()
    {
        var (s, e) = ShiftTimes.Interval(Day, T(8), T(16));
        Assert.Equal(new DateTime(2025, 3, 10, 8, 0, 0), s);
        Assert.Equal(new DateTime(2025, 3, 10, 16, 0, 0), e);
        Assert.False(ShiftTimes.EndsNextDay(T(8), T(16)));
    }

    [Fact]
    public void Overnight_shift_ends_next_day()
    {
        var (_, e) = ShiftTimes.Interval(Day, T(20), T(8));
        Assert.Equal(new DateTime(2025, 3, 11, 8, 0, 0), e);
        Assert.True(ShiftTimes.EndsNextDay(T(20), T(8)));
    }

    [Theory]
    [InlineData(20, 0, 10, true)]    // start is inside
    [InlineData(7, 59, 11, true)]    // next morning, still inside
    [InlineData(8, 0, 11, false)]    // end is exclusive
    [InlineData(19, 59, 10, false)]  // before start
    public void Covers_is_start_inclusive_end_exclusive(int h, int m, int day, bool expected) =>
        Assert.Equal(expected, ShiftTimes.Covers(Day, T(20), T(8), new DateTime(2025, 3, day, h, m, 0)));

    [Fact]
    public void Touching_shifts_do_not_overlap_but_crossing_ones_do()
    {
        var night = ShiftTimes.Interval(Day, T(20), T(8));
        Assert.False(ShiftTimes.Overlap(night, ShiftTimes.Interval(Day.AddDays(1), T(8), T(16))));
        Assert.True(ShiftTimes.Overlap(night, ShiftTimes.Interval(Day.AddDays(1), T(7), T(9))));
        Assert.True(ShiftTimes.Overlap(night, ShiftTimes.Interval(Day, T(22), T(23))));
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData(1, 2, null)]
    [InlineData(1, 2, 3)]
    public void Exactly_one_staff_member_is_required(int? doctor, int? nurse, int? helper)
    {
        var ex = Assert.Throws<ValidationFailedException>(() =>
            ShiftService.Validate(new CreateShiftDto(doctor, nurse, helper, Day, T(8), T(16))));
        Assert.Contains("staff", ex.Errors.Keys);
    }

    [Fact]
    public void Start_equal_to_end_is_rejected()
    {
        var ex = Assert.Throws<ValidationFailedException>(() =>
            ShiftService.Validate(new CreateShiftDto(null, 5, null, Day, T(8), T(8))));
        Assert.Contains("shiftEnd", ex.Errors.Keys);
    }

    [Fact]
    public void Valid_shift_returns_staff_type_and_id() =>
        Assert.Equal((StaffType.Helper, 7), ShiftService.Validate(new CreateShiftDto(null, null, 7, Day, T(20), T(8))));
}
