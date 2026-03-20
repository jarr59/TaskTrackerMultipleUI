using TaskTracker.Application.Persistence.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Data
{
    internal class TaskEntityRepo(TaskTrackerDbContext dbContext) : ITaskEntityRepo
    {
        public async Task Add(TaskEntity task) => await dbContext.TaskEntities.AddAsync(task);
    }
}
