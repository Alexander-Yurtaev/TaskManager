using Microsoft.EntityFrameworkCore;

namespace TaskManager.Data.SQLite;

public class LiteDataContext : DbContextBase
{
    #region Overrides of DbContext

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=TaskManager.db");
    }

    #endregion
}