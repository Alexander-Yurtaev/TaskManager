using System;
using Avalonia.Controls;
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
}