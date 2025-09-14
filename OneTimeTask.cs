// OneTimeTask.cs
// Concrete task with a single due date/time.

using System;

/// <summary>
/// Represents a task that has a single due date.
/// Demonstrates polymorphism by overriding TaskItem methods.
/// </summary>
public sealed class OneTimeTask : TaskItem
{
    public DueDate Due { get; set; }

    public OneTimeTask() : base("Untitled") { }

    public OneTimeTask(string title, DueDate due) : base(title) => Due = due;

    public override DateTime? NextDue()
        => IsDone ? (DateTime?)null : Due.Value;

    // One-time: completing = mark it done
    public override void OnCompleted()
    {
        IsDone = true;
    }

    public override string Describe()
    {
        var now = DateTime.Now;
        var status = IsDone ? "✅ Done" : (Due.IsOverdue(now) ? "⏰ Overdue" : "⏳ Pending");
        return $"{Id} | [OneTime] {Title} | Due: {Due.Value:g} | {status}";
    }
}
