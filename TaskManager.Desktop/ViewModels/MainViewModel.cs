using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using MsBox.Avalonia.Enums;
using TaskManager.Desktop.Models;
using TaskManager.Desktop.Services;

namespace TaskManager.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<MainViewModel> _logger;
    private readonly IMessageService _messageService;

    public MainViewModel(ITaskRepository repository, 
        ILogger<MainViewModel> logger,
        IMessageService messageService)
    {
        _repository = repository;
        _logger = logger;
        _messageService = messageService;
    }

    [ObservableProperty]
    private ObservableCollection<TaskItemViewModel> _taskItems = [];

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        try
        {
            var added = TaskItems
                .Where(t => t.IsNew)
                .Select(vm => vm.GetAppliedModel())
                .ToArray();

            var updated = TaskItems
                .Where(t => t is { HasChanged: true, IsDeleted: false })
                .Select(vm => vm.GetAppliedModel())
                .ToArray();

            await _repository.SaveAsync(added, updated);
            await LoadDataAsync();

            await _messageService.ShowInfoAsync("Сохранение", "Изменения сохранены");
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Ошибка при сохранении изменений");
            await _messageService.ShowErrorAsync("Ошибка при сохранении изменений", e);
        }
    }

    private bool CanSave()
    {
        return TaskItems.Any(t => t.HasChanged);
    }

    [RelayCommand]
    private async Task DeleteAsync(TaskItemViewModel vm)
    {
        try
        {
            if (vm.IsNew)
            {
                TaskItems.Remove(vm);
                return;
            }

            var result = await _messageService.ShowConfirmDialog("Удаление",
                $"Вы действительно хотите удалить задачу '{vm.Title}'?",
                ButtonEnum.YesNo, Icon.Question);

            if (result != ButtonResult.Yes) return;

            await _repository.DeleteAsync(vm.Model.Id);
            await LoadDataAsync();

            await _messageService.ShowInfoAsync("Удаление", "Задача удалена");
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Ошибка при удалении задачи");
            await _messageService.ShowErrorAsync("Ошибка при удалении задачи", e);
        }
    }

    public async Task LoadDataAsync()
    {
        try
        {
            var items = await _repository.GetTaskItemsAsync();

            if (items.Count == 0)
            {
                var item = new TaskItem { Title = "Test Task" };
                var completed = new TaskItem { Title = "Completed Test Task", IsCompleted = true };
                await _repository.SaveAsync([item, completed], []);
                items = await _repository.GetTaskItemsAsync();
            }

            foreach (var vm in TaskItems.ToArray())
            {
                vm.PropertyChanged -= VmOnPropertyChanged;
                TaskItems.Remove(vm);
            }
            
            foreach (var vm in items.Select(i => new TaskItemViewModel(i)).ToList())
            {
                AddItem(vm);
            }

            OnPropertyChanged(nameof(TaskItems));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Ошибка при выполнении метода MainViewModel.LoadDataAsync()");
            throw;
        }
    }

    public void AddItem(TaskItemViewModel vm)
    {
        vm.PropertyChanged += VmOnPropertyChanged;
        TaskItems.Add(vm);
        SaveCommand.NotifyCanExecuteChanged();
    }

    private void VmOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        SaveCommand.NotifyCanExecuteChanged();
    }
}
