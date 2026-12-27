using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskManager.Data.SQLite;

public class LiteDataContextFactory
    : IDesignTimeDbContextFactory<LiteDataContext>
{
    public LiteDataContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LiteDataContext>()
            .UseSqlite("Data Source=taskmanager.db")
            .Options;

        return new LiteDataContext(options);
    }
}