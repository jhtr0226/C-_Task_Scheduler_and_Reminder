// WeeklyRule.cs
// Recurs every 7 days.

using System;

public sealed class WeeklyRule : IRecurrenceRule
{
    public string Name => "Weekly";

    public DateTime Next(DateTime start, DateTime now)
    {
        if (now <= start) return start;

        // Weeks elapsed (rounded up) * 7 days
        var weeks = (int)Math.Ceiling((now - start).TotalDays / 7.0);
        return start.AddDays(7 * weeks);
    }
}
