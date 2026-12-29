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
    private ObservableCollection<ITaskItemWrapper> _taskItems = [];

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        try
        {
            var added = TaskItems
                .OfType<AddTaskItemWrapper>()
                .Select(vm => vm.GetAppliedModel())
                .ToArray();

            var updated = TaskItems
                .OfType<EditTaskItemWrapper>()
                .Where(t => t is { HasChanged: true })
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
        return TaskItems.Any(t => t is AddTaskItemWrapper { HasErrors: false } || 
                                  t is EditTaskItemWrapper { HasChanged: true });
    }

    [RelayCommand]
    private async Task DeleteAsync(ObservableObject item)
    {
        try
        {
            if (item is AddTaskItemWrapper model)
            {
                RemoveItemWithUnSubscribe(model);
                return;
            }

            if (item is not EditTaskItemWrapper editVm) return;

            var result = await _messageService.ShowConfirmDialog("Удаление",
                $"Вы действительно хотите удалить задачу '{editVm.Title}'?",
                ButtonEnum.YesNo, Icon.Question);

            if (result != ButtonResult.Yes) return;

            await _repository.DeleteAsync(editVm.Id);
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

            foreach (var vm in TaskItems.ToArray())
            {
                if (vm is AddTaskItemWrapper addItemVm)
                {
                    RemoveItemWithUnSubscribe(addItemVm);
                }
                else
                {
                    RemoveItem(vm);
                }
            }
            
            foreach (var vm in items.Select(i => new EditTaskItemWrapper(i)).ToList())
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

    public void AddItemWithSubscribe(AddTaskItemWrapper vm)
    {
        vm.PropertyChanged += VmOnPropertyChanged;
        AddItem(vm);
    }

    public void AddItem(ITaskItemWrapper vm)
    {
        TaskItems.Add(vm);
        SaveCommand.NotifyCanExecuteChanged();
    }

    public void RemoveItemWithUnSubscribe(AddTaskItemWrapper vm)
    {
        vm.PropertyChanged -= VmOnPropertyChanged;
        RemoveItem(vm);
    }

    public void RemoveItem(ITaskItemWrapper vm)
    {
        TaskItems.Remove(vm);
        SaveCommand.NotifyCanExecuteChanged();
    }

    private void VmOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        SaveCommand.NotifyCanExecuteChanged();
    }

    public AddTaskItemWrapper AddNewItem()
    {
        var errorTaskItem = TaskItems
            .OfType<AddTaskItemWrapper>()
            .FirstOrDefault(t => t.HasErrors);
        
        if (errorTaskItem is not null)
        {
            var message = errorTaskItem.GetErrors(nameof(AddTaskItemWrapper.Title)).FirstOrDefault()?.ErrorMessage ?? "Ошибка";
            _messageService.ShowWarningAsync(message);
            return errorTaskItem;
        }

        var item = new TaskItem
        {
            CreatedAt = DateTime.UtcNow
        };
        var itemVm = new AddTaskItemWrapper(item);
        AddItemWithSubscribe(itemVm);
        return itemVm;
    }
}
