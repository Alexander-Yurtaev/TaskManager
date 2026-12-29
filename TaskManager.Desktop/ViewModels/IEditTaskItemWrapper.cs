namespace TaskManager.Desktop.ViewModels;

public interface IEditTaskItemWrapper : ITaskItemWrapper
{
    new bool IsCompleted { get; set; }
}