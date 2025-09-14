// RecurrenceRuleFactory.cs
// Factory to map between a rule name string (persisted) and the corresponding strategy instance.

using System;

public static class RecurrenceRuleFactory
{
    /// <summary>
    /// Creates a recurrence rule instance from its human-readable name.
    /// </summary>
    public static IRecurrenceRule FromName(string name)
        => name?.ToLowerInvariant() switch
        {
            "weekly" => new WeeklyRule(),
            "monthly" => new MonthlyRule(),
            _ => new DailyRule()
        };

    /// <summary>
    /// Returns the name for a given rule (useful if you ever need the reverse mapping).
    /// </summary>
    public static string ToName(IRecurrenceRule rule) => rule.Name;
}
