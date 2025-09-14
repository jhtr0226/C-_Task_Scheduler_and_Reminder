// TaskItem.cs
// Abstract base class demonstrating inheritance and polymorphism for tasks.

using System;
using System.Text.Json.Serialization;

/// <summary>
/// Abstract base class for all task types (One-time, Recurring, etc).
/// Includes JSON polymorphic attributes so derived types serialize/deserialize cleanly.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(OneTimeTask), "one")]
[JsonDerivedType(typeof(RecurringTask), "rec")]
public abstract class TaskItem
{
    // Unique identifier (for mark/delete operations)
    public int Id { get; set; }

    // Short description
    public string Title { get; set; } = "";

    // Optional notes
    public string? Notes { get; set; }

    // Creation timestamp
    public DateTime CreatedAt { get; init; } = DateTime.Now;

    // True if the user marked it done
    public bool IsDone { get; set; }

    protected TaskItem(string title) => Title = title;

    /// <summary>
    /// Returns the next time this task is due (null if not applicable or already completed).
    /// Enables polymorphic scheduling behavior.
    /// </summary>
    public abstract DateTime? NextDue();

    /// <summary>
    /// Hook for custom completion logic in derived types.
    /// </summary>
    public abstract void OnCompleted();

    /// <summary>
    /// Human-readable description for console output.
    /// </summary>
    public abstract string Describe();
}
