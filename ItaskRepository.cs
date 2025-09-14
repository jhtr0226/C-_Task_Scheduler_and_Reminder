// ITaskRepository.cs
// Abstraction over persistence so we can swap JSON for DB later if we want.

using System;
using System.Collections.Generic;

public interface ITaskRepository
{
    List<TaskItem> GetAll();
    void SaveAll(List<TaskItem> items);
}
