using Microsoft.Extensions.DependencyInjection;
using System;
using Microsoft.EntityFrameworkCore;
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
        sc.AddLogging();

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
                options.UseSqlite(LiteDataContextFactory.ConnectionString),
            ServiceLifetime.Scoped);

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