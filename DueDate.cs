// DueDate.cs
// Simple value type used by OneTimeTask. Demonstrates "struct".

using System;

/// <summary>
/// Immutable value type representing a due date.
/// </summary>
public readonly struct DueDate
{
    public DateTime Value { get; }

    public DueDate(DateTime value) => Value = value;

    /// <summary>
    /// True if the provided time is past the due date.
    /// </summary>
    public bool IsOverdue(DateTime now) => now > Value;
}
