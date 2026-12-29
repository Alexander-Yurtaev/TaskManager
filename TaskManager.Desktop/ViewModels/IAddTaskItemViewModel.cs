namespace TaskManager.Desktop.ViewModels;

public interface IAddTaskItemViewModel : ITaskItemViewModel
{
    new string Title { get; set; }
    new bool IsCompleted { get; set; }
}