namespace ERS.Services;

/// <summary>
/// Shift interval rules (contract section 5), pure so they are easy to test.
/// A shift runs from shiftDate + start to shiftDate + end, and ends on the NEXT day when end &lt;= start.
/// Intervals are half-open: [start, end).
/// </summary>
public static class ShiftTimes
{
    public static bool EndsNextDay(TimeOnly start, TimeOnly end) => end <= start;

    public static (DateTime Start, DateTime End) Interval(DateOnly date, TimeOnly start, TimeOnly end)
    {
        var from = date.ToDateTime(start);
        var to = (EndsNextDay(start, end) ? date.AddDays(1) : date).ToDateTime(end);
        return (from, to);
    }

    /// <summary>True when <paramref name="at"/> lies inside the shift (start &lt;= at &lt; end).</summary>
    public static bool Covers(DateOnly date, TimeOnly start, TimeOnly end, DateTime at)
    {
        var (from, to) = Interval(date, start, end);
        return from <= at && at < to;
    }

    /// <summary>True when two shifts share any moment. Touching ends (08:00 end, 08:00 start) do not overlap.</summary>
    public static bool Overlap((DateTime Start, DateTime End) a, (DateTime Start, DateTime End) b) =>
        a.Start < b.End && b.Start < a.End;
}
