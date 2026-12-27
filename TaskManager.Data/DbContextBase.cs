using Microsoft.EntityFrameworkCore;
using TaskManager.Data.Entities;

namespace TaskManager.Data;

public abstract class DbContextBase : DbContext
{
    public DbSet<TaskItem> TaskItems { get; set; }
}