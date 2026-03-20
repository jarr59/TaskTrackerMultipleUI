using TaskTracker.Application.Persistence.Interfaces;

namespace TaskTracker.Infrastructure.Data
{
    internal class RepoBase(TaskTrackerDbContext dbContext) : IRepoBase
    {
        public async Task SaveChanges() => await dbContext.SaveChangesAsync();
    }
}
