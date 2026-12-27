using AutoMapper;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TaskManager.Data.SQLite;
using TaskManager.Desktop.Services;

namespace TaskManager.Tests;

public class RepositoryTests : IDisposable, IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LiteDataContext _context;
    private readonly ITaskRepository _taskRepository;

    public RepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LiteDataContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new LiteDataContext(options);
        _context.Database.EnsureCreated();
        _taskRepository = new LiteDbTaskRepository(_context, CreateMapper());
    }

    [Fact]
    public async Task GetAllTasksAsync()
    {
        var tasks = await _taskRepository.GetTaskItemsAsync();
        tasks.Should().NotBeNull();
    }

    #region Private Methods

    private IMapper CreateMapper()
    {
        return CreateConfig().CreateMapper();
    }

    private MapperConfiguration CreateConfig()
    {
        return new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<Desktop.Profilers>();
        }, new NullLoggerFactory());
    }


    #endregion Private Methods

    #region IDisposable

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    #endregion IDisposable
}