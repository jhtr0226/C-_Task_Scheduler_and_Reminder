// ConsoleNotifier.cs
// Console-based notifier that beeps and prints a reminder line.

using System;

public sealed class ConsoleNotifier : INotifier
{
    public void Notify(TaskItem task, DateTime dueAt)
    {
        // Some terminals don't support Beep; swallow any exception
        try { Console.Beep(); } catch { /* ignore */ }


        Console.WriteLine($"Task #{task.Id} OVERDUE! ({task.Title})");


        Console.WriteLine($"Task #{task.Id} due soon at {dueAt:t} ({task.Title})");

        Console.Write("> press Enter to continue ");
    }
}




