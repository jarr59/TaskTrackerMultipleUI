namespace TaskTracker.Application.Features.Commands
{
    internal interface ICommandBase<TCommand, TOutput>
    {
        Task<TOutput> Handle(TCommand command);
    }
}
