using TaskTracker.Domain.CustomExceptions;
using TaskTracker.Domain.Enums;
using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Domain.Entities
{
    public class TaskEntity : IEntity
    {
        protected TaskEntity() { }
        public TaskEntity(string description,
                          Status status)
        {
            Description = description;
            Status = status;
            CreatedAt = DateTimeOffset.Now;
        }

        public int Id { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }

        public void IsValid()
        {
            if (string.IsNullOrEmpty(Description))
                throw new FriendlyException($"{nameof(Description)} is required", ExceptionType.FieldRequired);
        }
    }
}
