using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using TaskManager.Data;

namespace TaskManager.Desktop.Services;

public class LiteDbTaskRepository : ITaskRepository
{
    private readonly DbContextBase _dbContext;
    private readonly IMapper _mapper;

    public LiteDbTaskRepository(DbContextBase dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    #region Implementation of ITaskRepository

    public async Task<List<Models.TaskItem>> GetTaskItemsAsync()
    {
        var entities = await _dbContext.TaskItems
            .Where(t => !t.IsDeleted)
            .ToListAsync();

        var result = _mapper.Map<List<Models.TaskItem>>(entities.ToList());
        return result;
    }

    #endregion
}