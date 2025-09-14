// ReminderService.cs
// - Normal mode: notify once when a task is due within the look-ahead window.
// - For simplicity, demo mode has been removed. This service only runs in normal mode.

using Timer = System.Timers.Timer;
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class ReminderService
{
    private readonly ITaskRepository _repo;
    private readonly INotifier _notifier;

    // Normal reminder behavior
    private readonly TimeSpan _window;   // look-ahead window for reminders (e.g., 5 min)
    private readonly Timer _timer;       // how often to check tasks
    private readonly HashSet<(int, DateTime)> _sent = new();  // avoid duplicates per (taskId, due)

    public bool Enabled => _timer.Enabled;

    /// <param name="window">Look-ahead window to consider "due soon".</param>
    /// <param name="checkInterval">How often to scan tasks.</param>
    public ReminderService(
        ITaskRepository repo,
        INotifier notifier,
        TimeSpan window,
        TimeSpan checkInterval)
    {
        _repo = repo;
        _notifier = notifier;
        _window = window;

        _timer = new Timer(checkInterval.TotalMilliseconds)
        {
            AutoReset = true,
            Enabled = false
        };
        _timer.Elapsed += OnTick;
    }

    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();

    private void OnTick(object? s, System.Timers.ElapsedEventArgs e)
    {
        var now = DateTime.Now;
        var soon = now + _window;

        var all = _repo.GetAll()
            .Where(t => !t.IsDone)
            .Select(t => (Task: t, Next: t.NextDue()))
            .Where(x => x.Next.HasValue)
            .Select(x => (x.Task, Due: x.Next!.Value))
            .ToList();

        // 1) OVERDUE: Due < now
        var overdue = all.Where(x => x.Due < now)
                         .OrderBy(x => x.Due);
        foreach (var (task, due) in overdue)
        {
            var key = (task.Id, due);
            if (_sent.Contains(key)) continue;
            _sent.Add(key);
            _notifier.Notify(task, due);
        }

        // 2) DUE SOON: now <= Due <= now + window
        var dueSoon = all.Where(x => x.Due >= now && x.Due <= soon)
                         .OrderBy(x => x.Due);
        foreach (var (task, due) in dueSoon)
        {
            var key = (task.Id, due);
            if (_sent.Contains(key)) continue;
            _sent.Add(key);
            _notifier.Notify(task, due);
        }

        // occasional cleanup
        if (_sent.Count > 1000)
        {
            var cutoff = now - TimeSpan.FromHours(1);
            _sent.RemoveWhere(k => k.Item2 < cutoff);
        }
    }
}



