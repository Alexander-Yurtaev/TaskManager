using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data.SQLite;

namespace TaskManager.Tests;

public class RepositoryTests : IDisposable, IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LiteDataContext _context;

    public RepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LiteDataContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new LiteDataContext(options);

        _context.Database.EnsureCreated();
    }

    [Fact]
    public void GetAllTasks()
    {

    }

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

    #endregion
}