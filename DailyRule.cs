// DailyRule.cs
// Recurs every 1 day.

using System;

public sealed class DailyRule : IRecurrenceRule
{
    public string Name => "Daily";

    public DateTime Next(DateTime start, DateTime now)
    {
        // If we haven't reached start yet, next is the start.
        if (now <= start) return start;

        // Compute how many full days have elapsed since start and advance
        var days = (int)Math.Ceiling((now - start).TotalDays);
        return start.AddDays(days);
    }
}
