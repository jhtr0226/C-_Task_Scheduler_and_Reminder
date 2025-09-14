// IRecurrenceRule.cs
// Strategy interface for recurrence rules used by RecurringTask.

using System;

public interface IRecurrenceRule
{
    // For display and persistence factory mapping
    string Name { get; }

    // Given a start and the current time, compute the NEXT occurrence at/after now.
    DateTime Next(DateTime start, DateTime now);
}
