using Avalonia.Controls;
using TaskManager.Desktop.ViewModels;

namespace TaskManager.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}