// RecurringTask.cs
// Recurring task using a recurrence strategy (Daily/Weekly/Monthly) and
// a completion counter (auto-complete after X occurrences).

using System;
using System.Text.Json.Serialization;

public sealed class RecurringTask : TaskItem
{
    // First occurrence
    public DateTime Start { get; set; }

    // Name persisted to reconstruct the strategy
    public string RuleName { get; set; } = "Daily";

    // Optional limit: complete after this many successful completions.
    // 0 or null => infinite (never auto-complete).
    public int? TargetCount { get; set; } = null;

    // How many times the user has completed this recurring task
    public int CompletedCount { get; set; } = 0;

    [JsonIgnore]
    public IRecurrenceRule Rule => RecurrenceRuleFactory.FromName(RuleName);

    public RecurringTask() : base("Untitled") { }

    // convenience ctor: default infinite unless caller sets TargetCount afterwards
    public RecurringTask(string title, DateTime start, string ruleName) : base(title)
    {
        Start = start;
        RuleName = ruleName;
    }

    public override DateTime? NextDue()
        => IsDone ? (DateTime?)null : Rule.Next(Start, DateTime.Now);

    // Completing one occurrence increments the counter.
    // If it reaches TargetCount (when provided), we set IsDone = true.
    public override void OnCompleted()
    {
        if (IsDone) return;                // already archived
        CompletedCount++;

        if (TargetCount.HasValue && TargetCount.Value > 0 &&
            CompletedCount >= TargetCount.Value)
        {
            IsDone = true;                 // auto-completed after reaching target
        }
        // NOTE: we DO NOT move Start here; Rule.Next(Start, now) always finds the next occurrence.

    }

    public override string Describe()
    {
        var next = NextDue();
        var progress = TargetCount.HasValue && TargetCount.Value > 0
            ? $" {CompletedCount}/{TargetCount}"
            : $" {CompletedCount}✓";

        var state = IsDone ? "✅ Done" : "⏳ Active";
        var nextTxt = next.HasValue ? next.Value.ToString("g") : "—";
        return $"{Id} | [Recurring:{RuleName}{progress}] {Title} | Next: {nextTxt} | {state}";
    }
}
