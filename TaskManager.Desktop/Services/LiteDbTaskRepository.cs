using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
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
            .AsNoTracking()
            .Where(t => !t.IsDeleted)
            .ToListAsync();

        var result = _mapper.Map<List<TaskItem>>(entities);
        return result;
    }

    public async Task SaveAsync(TaskItem[] added, TaskItem[] updated, Guid[] removed)
    {
        var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            AddTaskItems(added);
            await UpdateTaskItemsAsync(updated);
            await RemoveTaskItemsAsync(removed);

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    #endregion  Implementation of ITaskRepository

    #region Private Mathods

    private void AddTaskItems(TaskItem[] tasks)
    {
        foreach (var model in tasks)
        {
            model.CreatedAt = DateTime.UtcNow;
            var entity = _mapper.Map<Data.Entities.TaskItem>(model);
            _dbContext.TaskItems.Add(entity);
        }
    }

    private async Task UpdateTaskItemsAsync(TaskItem[] tasks)
    {
        foreach (var model in tasks)
        {
            var entity = await _dbContext.TaskItems.FindAsync(model.Id);

            if (entity == null)
            {
                throw new InvalidOperationException($"Задача с Id={model.Id} не найдена.");
            }

            entity.IsCompleted = model.IsCompleted;
        }
    }

    private async Task RemoveTaskItemsAsync(Guid[] ids)
    {
        foreach (var id in ids)
        {
            var entity = await _dbContext.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

            if (entity == null)
            {
                throw new InvalidOperationException($"Задача с Id={id} не найдена.");
            }

            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
        }
    }

    #endregion Private Mathods
}