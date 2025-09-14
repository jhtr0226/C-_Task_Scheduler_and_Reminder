// MonthlyRule.cs
// Recurs every 1 month, preserving the day component when possible.

using System;

public sealed class MonthlyRule : IRecurrenceRule
{
    public string Name => "Monthly";

    public DateTime Next(DateTime start, DateTime now)
    {
        if (now <= start) return start;

        // Add months until the next date is >= now
        var next = start;
        while (next < now) next = next.AddMonths(1);
        return next;
    }
}
