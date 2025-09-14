// Menu.cs
// Handles all console input/output and delegates work to TaskService.
// Adds: Console.Clear() on each action, list before mark/delete, delete confirmation,
// and confirmation messages after operations.

using System;
using System.Linq;

public class Menu
{
    private readonly TaskService _svc;

    public Menu(TaskService svc) => _svc = svc;

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Task Scheduler ===");
            Console.WriteLine("1) Add one-time task");
            Console.WriteLine("2) Add recurring task");
            Console.WriteLine("3) List tasks (all, next due)");
            Console.WriteLine("4) List tasks (due today)");
            Console.WriteLine("5) Mark done");
            Console.WriteLine("6) Delete");
            Console.WriteLine("7) Toggle reminders (currently: " + (_svc.RemindersEnabled ? "ON" : "OFF") + ")");
            Console.WriteLine("0) Exit");
            Console.Write("Choose: ");
            var choice = (Console.ReadLine() ?? "").Trim();

            switch (choice)
            {
                case "1": AddOneTime(); break;
                case "2": AddRecurring(); break;
                case "3": ListAll(pause: true); break;
                case "4": ListToday(pause: true); break;
                case "5": MarkDone(); break;
                case "6": Delete(); break;
                case "7": ToggleReminders(); break;
                case "0":
                    _svc.Save();
                    _svc.StopReminders();
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    private void AddOneTime()
    {
        Console.Clear();
        Console.WriteLine("Add One-Time Task");
        Console.Write("Title: ");
        var title = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title required.");
            Pause();
            return;
        }

        Console.Write("Due (yyyy-MM-dd HH:mm): ");
        if (!DateTime.TryParse(Console.ReadLine(), out var due))
        {
            Console.WriteLine("Invalid date/time.");
            Pause();
            return;
        }

        _svc.AddOneTime(title, due);
        Console.WriteLine("Task added.");
        Pause();
    }

    private void AddRecurring()
    {
        Console.Clear();
        Console.WriteLine("Add Recurring Task");
        Console.Write("Title: ");
        var title = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title required.");
            Pause();
            return;
        }

        Console.Write("Start (yyyy-MM-dd HH:mm): ");
        if (!DateTime.TryParse(Console.ReadLine(), out var start))
        {
            Console.WriteLine("Invalid date/time.");
            Pause();
            return;
        }

        Console.Write("Pattern (Daily/Weekly/Monthly): ");
        var raw = (Console.ReadLine() ?? "Daily").Trim();
        var ruleName = raw.Equals("weekly", StringComparison.OrdinalIgnoreCase)
            ? "Weekly"
            : raw.Equals("monthly", StringComparison.OrdinalIgnoreCase)
                ? "Monthly"
                : "Daily";

        Console.Write("How many times to complete before auto-done? (0 or blank = infinite): ");
        var targetRaw = (Console.ReadLine() ?? "").Trim();
        int targetParsed;
        int? target = null;
        if (int.TryParse(targetRaw, out targetParsed) && targetParsed > 0)
            target = targetParsed;

        _svc.AddRecurring(title, start, ruleName, target);
        Console.WriteLine(target.HasValue
            ? $"Recurring task added with target {target.Value} completions."
            : "Recurring task added (infinite).");
        Pause();
    }

    private void ListAll(bool pause = false)
    {
        Console.Clear();
        Console.WriteLine("All Tasks (ordered by Next Due):\n");
        var items = _svc.ListAllOrdered().ToList();
        if (!items.Any())
        {
            Console.WriteLine("No tasks.");
        }
        else
        {
            foreach (var t in items)
                Console.WriteLine(t.Describe());
        }
        if (pause) Pause();
    }

    private void ListToday(bool pause = false)
    {
        Console.Clear();
        Console.WriteLine("Tasks Due Today:\n");
        var items = _svc.ListDueToday().ToList();
        if (!items.Any())
        {
            Console.WriteLine("No tasks due today.");
        }
        else
        {
            foreach (var t in items)
                Console.WriteLine(t.Describe());
        }
        if (pause) Pause();
    }

    private void MarkDone()
    {
        ListAll();
        Console.Write("\nEnter Task Id to mark done: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid number.");
            Pause();
            return;
        }

        if (_svc.MarkDone(id))
        {
            var t = _svc.GetById(id);
            if (t is RecurringTask rt)
            {
                if (rt.IsDone && rt.TargetCount.HasValue)
                    Console.WriteLine($"Marked complete. Target reached ({rt.CompletedCount}/{rt.TargetCount}). Task auto-completed.");
                else if (rt.TargetCount.HasValue)
                    Console.WriteLine($"Marked complete. Progress: {rt.CompletedCount}/{rt.TargetCount}.");
                else
                    Console.WriteLine($"Marked complete. Total times completed: {rt.CompletedCount}.");
            }
            else
            {
                Console.WriteLine("Marked as done.");
            }
        }
        else
        {
            Console.WriteLine("Task not found.");
        }

        Pause();
    }

    private void Delete()
    {
        // Show list first to make selection easier
        ListAll();
        Console.Write("\nEnter Task Id to delete: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid number.");
            Pause();
            return;
        }

        Console.Write("Are you sure you want to delete this task? (y/n): ");
        var confirm = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        if (confirm != "y" && confirm != "yes")
        {
            Console.WriteLine("Deletion canceled.");
            Pause();
            return;
        }

        if (_svc.Delete(id))
            Console.WriteLine("Task deleted.");
        else
            Console.WriteLine("Task not found.");

        Pause();
    }

    private void ToggleReminders()
    {
        if (_svc.RemindersEnabled)
        {
            _svc.StopReminders();
            Console.WriteLine("Reminders turned OFF.");
        }
        else
        {
            _svc.StartReminders();
            Console.WriteLine("Reminders turned ON.");
        }
        Pause();
    }

    private static void Pause()
    {
        Console.Write("\nPress Enter to continue...");
        Console.ReadLine();
    }
}

