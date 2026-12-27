using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using System;
using TaskManager.Desktop.DI;
using TaskManager.Desktop.Services;
using TaskManager.Desktop.Views;

namespace TaskManager.Desktop;

public partial class App : Application
{

    public IServiceProvider ServiceProvider { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ServiceProvider = ServiceCollectionHelper.GetServiceCollection();

        DatabaseInitializer.Initialize(ServiceProvider);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = ServiceProvider.GetService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }
}