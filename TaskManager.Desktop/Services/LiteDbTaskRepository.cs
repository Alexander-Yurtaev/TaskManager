using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();

        var result = _mapper.Map<List<TaskItem>>(entities);
        return result;
    }

    public async Task SaveAsync(TaskItem[] added, TaskItem[] updated)
    {
        var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            AddTaskItems(added);
            await UpdateTaskItemsAsync(updated);
            
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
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

    #endregion  Implementation of ITaskRepository

    #region Private Mathods

    private void AddTaskItems(TaskItem[] tasks)
    {
        foreach (var model in tasks)
        {
            model.CreatedAt = DateTime.UtcNow;
            var entity = _mapper.Map<Data.Entities.TaskItem>(model);

            ValidateEntity(entity);
            _dbContext.TaskItems.Add(entity);
        }
    }

    private async Task UpdateTaskItemsAsync(TaskItem[] tasks)
    {
        foreach (var model in tasks)
        {
            var entity = await _dbContext.TaskItems
                .FirstOrDefaultAsync(t => t.Id == model.Id && !t.IsDeleted);

            if (entity == null)
            {
                throw new InvalidOperationException($"Задача с Id={model.Id} не найдена.");
            }

            entity.IsCompleted = model.IsCompleted;
            ValidateEntity(entity);
        }
    }

    private void ValidateEntity(Data.Entities.TaskItem entity)
    {
        Validator.ValidateObject(entity, 
            new ValidationContext(entity), 
            validateAllProperties: true);
    }

    #endregion Private Mathods
}