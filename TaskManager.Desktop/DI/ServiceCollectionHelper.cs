using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.IO;
using TaskManager.Data;
using TaskManager.Data.SQLite;
using TaskManager.Desktop.Services;
using TaskManager.Desktop.ViewModels;
using TaskManager.Desktop.Views;

namespace TaskManager.Desktop.DI;

public static class ServiceCollectionHelper
{
    private static ServiceCollection? _serviceCollection;

    public static IServiceProvider GetServiceCollection()
    {
        if (_serviceCollection == null)
        {
            _serviceCollection = [];
            _serviceCollection
                .UseLogging()
                .UseMessageService()
                .UseAutoMapper()
                .UseDbContext()
                .UseRepositories()
                .UseMainViewModel();
        }

        return _serviceCollection.BuildServiceProvider();
    }

    private static ServiceCollection UseLogging(this ServiceCollection sc)
    {
        var logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TaskManager",
            "Logs",
            "log-.txt");

        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                fileSizeLimitBytes: 10 * 1024 * 1024,
                rollOnFileSizeLimit: true,
                shared: true)
            .CreateLogger();

        sc.AddLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddSerilog(Log.Logger, dispose: false);
        });

        return sc;
    }

    private static ServiceCollection UseAutoMapper(this ServiceCollection sc)
    {
        sc.AddAutoMapper(cfg => { }, typeof(Profilers));

        return sc;
    }

    private static ServiceCollection UseDbContext(this ServiceCollection sc)
    {
        sc.AddDbContext<DbContextBase, LiteDataContext>(options =>
                options.UseSqlite(LiteDataContextFactory.ConnectionString));

        return sc;
    }

    private static ServiceCollection UseRepositories(this ServiceCollection sc)
    {
        sc.AddScoped<ITaskRepository, LiteDbTaskRepository>();

        return sc;
    }

    private static ServiceCollection UseMainViewModel(this ServiceCollection cs)
    {
        cs.AddSingleton<MainViewModel>();
        cs.AddSingleton<MainWindow>();

        return cs;
    }

    private static ServiceCollection UseMessageService(this ServiceCollection sc)
    {
        sc.AddScoped<IMessageService, MessageService>();

        return sc;
    }
}