namespace TaskManager.Desktop.ViewModels;

public interface IEditTaskItemViewModel : ITaskItemViewModel
{
    new bool IsCompleted { get; set; }
}