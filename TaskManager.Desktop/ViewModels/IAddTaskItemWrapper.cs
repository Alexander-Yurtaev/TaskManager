namespace TaskManager.Desktop.ViewModels;

public interface IAddTaskItemWrapper : ITaskItemWrapper
{
    new string Title { get; set; }
    new bool IsCompleted { get; set; }
}