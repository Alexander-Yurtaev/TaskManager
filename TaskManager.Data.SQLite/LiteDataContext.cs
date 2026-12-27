using Microsoft.EntityFrameworkCore;
using TaskManager.Data.Entities;

namespace TaskManager.Data.SQLite;

public class LiteDataContext : DbContext
{
    public DbSet<TaskItem> TaskItems { get; set; }
}