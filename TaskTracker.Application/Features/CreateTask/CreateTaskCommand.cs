using TaskTracker.Domain.Enums;

namespace TaskTracker.Application.Features.CreateTask
{
    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    public sealed record CreateTaskCommand(string Description, Status Status);
}
