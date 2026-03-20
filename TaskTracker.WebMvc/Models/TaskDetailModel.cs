using TaskTracker.Domain.Enums;

namespace TaskTracker.WebMvc.Models
{
    public class TaskDetailModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public Status Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public bool IsDetail { get; set; }
    }
}
