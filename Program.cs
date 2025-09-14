// Program.cs
// Entry point for the console app. Here we compose the application's parts
// (repository, notifier, reminder service, domain service, and menu) and then
// hand off control to the Menu loop.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var repo = new JsonTaskRepository("tasks.json");
            var notifier = new ConsoleNotifier();

            // Real reminders: due-soon window = 2 min; check every 20s
            var reminder = new ReminderService(
                repo,
                notifier,
                TimeSpan.FromMinutes(1),
                TimeSpan.FromSeconds(20)
            );

            var service = new TaskService(repo, reminder);
            service.StartReminders(); // auto-start; or toggle via menu option 7

            var menu = new Menu(service);
            menu.Run();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}