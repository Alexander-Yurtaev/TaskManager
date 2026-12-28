using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using TaskManager.Desktop.Models;
using TaskManager.Desktop.Services;
using TaskManager.Desktop.ViewModels;

namespace TaskManager.Desktop.Views;

public partial class MainWindow : Window
{
    private readonly IMessageService _messageService;

    public MainWindow(MainViewModel viewModel, IMessageService messageService)
    {
        _messageService = messageService;
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;
        DataContext = viewModel;
    }

    private async void OnDataContextChanged(object? sender, EventArgs e)
    {
        try
        {
            if (DataContext is not MainViewModel viewModel) return;
            await viewModel.LoadDataAsync();
        }
        catch (Exception ex)
        {
            await _messageService.ShowInfoAsync("Ошибка при загрузке данных", ex.Message);
        }
    }

    private void InputElement_OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        if (sender is not DataGrid grid) return;
        if (grid.DataContext is not MainViewModel vm) return;

        if (vm.TaskItems.Any(i => i.IsNew)) return;

        var item = new TaskItem
        {
            CreatedAt = DateTime.UtcNow
        };
        var itemVm = new TaskItemViewModel(item);
        vm.AddItem(itemVm);
        grid.SelectedItem = itemVm;
    }

    private void DataGrid_OnBeginningEdit(
        object? sender,
        DataGridBeginningEditEventArgs e)
    {
        if (e.Row.DataContext is not TaskItemViewModel item ||
            !item.IsEditing)
        {
            e.Cancel = true;
        }
    }
}