using Microsoft.EntityFrameworkCore;

namespace TaskManager.Data.SQLite;

public class LiteDataContext : DbContextBase
{
    public const string ConnectionString = "Data Source=taskmanager.db";

    public LiteDataContext(DbContextOptions<LiteDataContext> options)
        : base(options)
    {
    }
}