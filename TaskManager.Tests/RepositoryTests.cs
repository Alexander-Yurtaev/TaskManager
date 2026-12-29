using AutoMapper;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System.ComponentModel.DataAnnotations;
using TaskManager.Data.SQLite;
using TaskManager.Desktop.Models;
using TaskManager.Desktop.Services;

namespace TaskManager.Tests;

public class RepositoryTests : IDisposable, IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LiteDataContext _context;
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public RepositoryTests()
    {
        _mapper = CreateMapper();

        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LiteDataContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new LiteDataContext(options);
        _context.Database.EnsureCreated();
        _taskRepository = new LiteDbTaskRepository(_context, _mapper);
    }

    [Fact]
    public async Task GetAllTasksAsync()
    {
        // Arrange

        // Act
        var tasks = await _taskRepository.GetTaskItemsAsync();

        // Assert
        tasks.Should().NotBeNull();
    }

    [Fact]
    public async Task AddTasksAsync()
    {
        // Arrange
        var title = "Тестовое задание";
        var model = CreateTaskItem(title);

        // Act
        await _taskRepository.SaveAsync([model], []);

        // Assert
        var item = await _context.TaskItems.FirstOrDefaultAsync(t => t.Title == title, TestContext.Current.CancellationToken);
        item.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateTasksAsync()
    {
        // Arrange
        var model = CreateTaskItem("Тестовое задание");
        var entity = _mapper.Map<Data.Entities.TaskItem>(model);
        _context.TaskItems.Add(entity);
        await _context.SaveChangesAsync(TestContext.Current.CancellationToken);
        model.Id = entity.Id;

        // Act
        model.IsCompleted = true;
        await _taskRepository.SaveAsync([], [model]);

        // Assert
        var updatedEntity = await _context.TaskItems
            .FindAsync([entity.Id], TestContext.Current.CancellationToken);

        updatedEntity.Should().NotBeNull();
        updatedEntity.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task RemoveTaskItemsAsync()
    {
        // Arrange
        var model = CreateTaskItem("Тестовое задание");
        var entity = _mapper.Map<Data.Entities.TaskItem>(model);
        _context.TaskItems.Add(entity);
        await _context.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act
        await _taskRepository.DeleteAsync(entity.Id);

        // Assert
        var deletedEntity = await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == entity.Id, TestContext.Current.CancellationToken);

        deletedEntity.Should().NotBeNull();
        deletedEntity.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task TryAddTaskWithoutTitle()
    {
        // Arrange
        var model = CreateTaskItem("");

        // Act
        var act = async () => await _taskRepository.SaveAsync([model], []);

        // Assert
        await act.Should()
            .ThrowAsync<ValidationException>("Задача без заголовка не должна сохраняться");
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

    private TaskItem CreateTaskItem(string title)
    {
        var model = new TaskItem
        {
            Title = title,
            CreatedAt = DateTime.UtcNow,
        };

        return model;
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