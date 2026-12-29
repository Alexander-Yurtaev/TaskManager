using System;
using System.ComponentModel;

namespace TaskManager.Desktop.ViewModels;

public interface ITaskItemWrapper : INotifyPropertyChanged
{
    Guid Id { get; }
    string Title { get; set; }
    bool IsCompleted { get; }
    DateTime CreatedAt { get; }
}