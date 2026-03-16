using TaskTracker.Domain.CustomExceptions;
using TaskTracker.Domain.Enums;
using TaskTracker.Domain.Interfaces;

namespace TaskTracker.Domain.Entities
{
    public class TaskEntity : IEntity
    {
        protected TaskEntity() { }
        public TaskEntity(int id,
                          string description,
                          Status status,
                          DateTime createdAt,
                          DateTime updatedAt)
        {
            Id = id;
            Description = description;
            Status = status;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public int Id { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public void IsValid()
        {
            if (string.IsNullOrEmpty(Description))
                throw new FriendlyException($"{nameof(Description)} is required", ExceptionType.FieldRequired);
        }
    }
}
