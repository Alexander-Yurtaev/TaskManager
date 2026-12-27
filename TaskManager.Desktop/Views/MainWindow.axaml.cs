using System;
using Avalonia.Controls;
using TaskManager.Desktop.ViewModels;

namespace TaskManager.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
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
            throw;
        }
    }
}