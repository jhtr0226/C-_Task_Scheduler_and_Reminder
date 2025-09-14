// TaskService.cs
// "Application service" layer that coordinates repository operations and domain logic.
// Keeps Menu thin and encapsulates business operations in one place.

using System;
using System.Collections.Generic;
using System.Linq;

public class TaskService
{
    private readonly ITaskRepository _repo;
    private readonly ReminderService _reminder;

    public bool RemindersEnabled => _reminder.Enabled;

    public TaskService(ITaskRepository repo, ReminderService reminder)
    {
        _repo = repo;
        _reminder = reminder;
    }

    /// <summary>
    /// Compute the next integer ID based on current items. Persists across runs because it's
    /// recomputed from saved data.
    /// </summary>
    private int NextId(List<TaskItem> items)
        => items.Count == 0 ? 1 : items.Max(t => t.Id) + 1;

    /// <summary>
    /// Add a one-time task with a concrete due date/time.
    /// </summary>
    public void AddOneTime(string title, DateTime due)
    {
        var items = _repo.GetAll();
        var t = new OneTimeTask(title, new DueDate(due))
        {
            Id = NextId(items)
        };
        items.Add(t);
        _repo.SaveAll(items);
    }

    /// <summary>
    /// Add a recurring task with a start and recurrence rule (Daily, Weekly, Monthly).
    /// </summary>
    public void AddRecurring(string title, DateTime start, string ruleName, int? targetCount = null)
    {
        var items = _repo.GetAll();
        var t = new RecurringTask(title, start, ruleName)
        {
            Id = NextId(items),
            TargetCount = (targetCount.HasValue && targetCount.Value > 0) ? targetCount : null
        };
        items.Add(t);
        _repo.SaveAll(items);
    }

    /// <summary>
    /// Return all tasks sorted by their next due date (nulls last), then by title.
    /// </summary>
    public IEnumerable<TaskItem> ListAllOrdered()
        => _repo.GetAll()
                .OrderBy(t => t.NextDue() ?? DateTime.MaxValue)
                .ThenBy(t => t.Title);

    /// <summary>
    /// Return tasks whose next due is within today's date window.
    /// </summary>
    public IEnumerable<TaskItem> ListDueToday()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        return _repo.GetAll()
            .Where(t =>
            {
                var nd = t.NextDue();
                return nd.HasValue && nd.Value >= today && nd.Value < tomorrow;
            })
            .OrderBy(t => t.NextDue());
    }

    /// <summary>
    /// Mark a task as completed (if it exists) and trigger its completion hook.
    /// </summary>
    public bool MarkDone(int id)
    {
        var items = _repo.GetAll();
        var t = items.FirstOrDefault(x => x.Id == id);
        if (t is null) return false;

        t.OnCompleted();   // polymorphic hook for specialized behavior
        _repo.SaveAll(items);
        return true;
    }

    /// <summary>
    /// Delete a task by Id.
    /// </summary>
    public bool Delete(int id)
    {
        var items = _repo.GetAll();
        var removed = items.RemoveAll(x => x.Id == id);
        if (removed == 0) return false;

        _repo.SaveAll(items);
        return true;
    }

    public TaskItem? GetById(int id)
    {
        return _repo.GetAll().FirstOrDefault(t => t.Id == id);
    }


    public void Save() => _repo.SaveAll(_repo.GetAll());

    public void StartReminders() => _reminder.Start();
    public void StopReminders() => _reminder.Stop();
}

