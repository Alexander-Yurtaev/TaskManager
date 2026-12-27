using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskManager.Data.SQLite;

public class LiteDataContextFactory
    : IDesignTimeDbContextFactory<LiteDataContext>
{
    public const string ConnectionString = "Data Source=taskmanager.db";

    public LiteDataContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LiteDataContext>()
            .UseSqlite(ConnectionString)
            .Options;

        return new LiteDataContext(options);
    }
}