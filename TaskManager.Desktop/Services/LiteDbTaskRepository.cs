using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using TaskManager.Data;
using TaskManager.Desktop.Models;

namespace TaskManager.Desktop.Services;

public class LiteDbTaskRepository : ITaskRepository
{
    private readonly DbContextBase _dbContext;
    private readonly IMapper _mapper;

    public LiteDbTaskRepository(DbContextBase dbContext, 
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    #region Implementation of ITaskRepository

    public async Task<List<TaskItem>> GetTaskItemsAsync()
    {
        var entities = await _dbContext.TaskItems
            .Where(t => !t.IsDeleted)
            .ToListAsync();

        var result = _mapper.Map<List<TaskItem>>(entities);
        return result;
    }

    public async Task AddTaskItemAsync(TaskItem model)
    {
        model.CreatedAt = DateTime.UtcNow;
        var entity = _mapper.Map<Data.Entities.TaskItem>(model);
        _dbContext.TaskItems.Add(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task CompletedTaskItemAsync(Guid id, bool isCompleted)
    {
        var entity = await _dbContext.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

        if (entity == null)
        {
            throw new InvalidOperationException($"Задача с Id={id} не найдена.");
        }

        entity.IsCompleted = isCompleted;
        await _dbContext.SaveChangesAsync();
    }

    public async Task RemoveTaskItemAsync(Guid id)
    {
        var entity = await _dbContext.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

        if (entity == null)
        {
            throw new InvalidOperationException($"Задача с Id={id} не найдена.");
        }

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();
    }

    #endregion
}