// INotifier.cs
// Notification strategy interface. We can implement Console, Toast, Email, etc.

using System;

public interface INotifier
{
    void Notify(TaskItem task, DateTime dueAt);
}
