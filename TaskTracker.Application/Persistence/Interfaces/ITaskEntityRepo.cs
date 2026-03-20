using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Persistence.Interfaces
{
    public interface ITaskEntityRepo
    {
        Task Add(TaskEntity task);
    }
}
