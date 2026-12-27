using Microsoft.EntityFrameworkCore;

namespace TaskManager.Data.SQLite;

public class LiteDataContext : DbContextBase
{
    public LiteDataContext(DbContextOptions<LiteDataContext> options)
        : base(options)
    {
    }
}