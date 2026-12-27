using Microsoft.Extensions.DependencyInjection;
using System;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data.SQLite;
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
                .UseDbContext()
                .UseMainViewModel();
        }

        return _serviceCollection.BuildServiceProvider();
    }

    private static ServiceCollection UseDbContext(this ServiceCollection sc)
    {
        sc.AddDbContext<DbContext, LiteDataContext>(ServiceLifetime.Scoped);

        return sc;
    }

    private static ServiceCollection UseMainViewModel(this ServiceCollection cs)
    {
        cs.AddSingleton<MainViewModel>();
        cs.AddSingleton<MainWindow>();

        return cs;
    }
}