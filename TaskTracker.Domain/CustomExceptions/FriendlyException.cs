using TaskTracker.Domain.Enums;

namespace TaskTracker.Domain.CustomExceptions
{
    public class FriendlyException : Exception
    {
        public ExceptionType Type { get; private set; }

        public FriendlyException(string message, ExceptionType exceptionType) : base(message) => Type = exceptionType;
    }
}
