using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using TaskManager.Desktop.Models;
using TaskManager.Desktop.Services;

namespace TaskManager.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<MainViewModel> _logger;

    public MainViewModel(ITaskRepository repository, ILogger<MainViewModel> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [ObservableProperty]
    private List<TaskItem> _taskItems = [];

    public async Task LoadDataAsync()
    {
        try
        {
            var items = await _repository.GetTaskItemsAsync();

            if (items.Count == 0)
            {
                var item = new TaskItem { Title = "Test Task" };
                await _repository.AddTaskItemAsync(item);

                item = new TaskItem { Title = "Completed Test Task", IsCompleted = true };
                await _repository.AddTaskItemAsync(item);

                items = await _repository.GetTaskItemsAsync();
            }

            TaskItems = items;
            OnPropertyChanged(nameof(TaskItems));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Ошибка при выполнении метода MainViewModel.LoadDataAsync()");
            throw;
        }
    }
}
