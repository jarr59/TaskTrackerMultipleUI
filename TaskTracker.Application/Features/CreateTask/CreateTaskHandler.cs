using TaskTracker.Application.Features.Commands;
using TaskTracker.Application.Persistence.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Features.CreateTask
{
    public class CreateTaskHandler(ITaskEntityRepo taskEntityRepo, IRepoBase repoBase) : ICommandBase<CreateTaskCommand, TaskEntity>
    {
        public async Task<TaskEntity> Handle(CreateTaskCommand command)
        {
            TaskEntity taskEntity = new(description: command.Description, status: command.Status);

            await taskEntityRepo.Add(taskEntity);

            await repoBase.SaveChanges();

            return taskEntity;
        }
    }
}
