using System;

namespace TaskManager.Desktop.ViewModels;

public interface ITaskItemViewModel
{
    Guid Id { get; }
    string Title { get; set; }
    bool IsCompleted { get; }
    DateTime CreatedAt { get; }
}