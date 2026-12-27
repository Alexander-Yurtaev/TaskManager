using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Desktop.Models;

namespace TaskManager.Desktop.Services;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetTaskItemsAsync();
    Task AddTaskItemAsync(TaskItem task);
    Task CompletedTaskItemAsync(Guid id, bool isCompleted);
    Task RemoveTaskItemAsync(Guid id);
}