using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using TaskManager.Desktop.DI;
using TaskManager.Desktop.Services;
using TaskManager.Desktop.Views;

namespace TaskManager.Desktop;

public partial class App : Application
{
    public App()
    {
        AppDomain.CurrentDomain.UnhandledException +=
            (_, e) =>
            {

                if (e.ExceptionObject is Exception ex)
                {
                    var log = ServiceProvider.GetRequiredService<ILogger<App>>();
                    log.LogError(ex, "Необработанное исключение в AppDomain");
                }
            };

        TaskScheduler.UnobservedTaskException +=
            (_, e) =>
            {
                var log = ServiceProvider.GetRequiredService<ILogger<App>>();
                log.LogError(e.Exception, "Необработанное исключение задачи");
                e.SetObserved();
            };

        Avalonia.Threading.Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            var log = ServiceProvider.GetRequiredService<ILogger<App>>();
            log.LogError(e.Exception, "Необработанное исключение пользовательского интерфейса");
            e.Handled = true;
        };
    }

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