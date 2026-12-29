using System;

namespace TaskManager.Desktop.ViewModels;

public interface ITaskItemWrapper
{
    Guid Id { get; }
    string Title { get; set; }
    bool IsCompleted { get; }
    DateTime CreatedAt { get; }
}