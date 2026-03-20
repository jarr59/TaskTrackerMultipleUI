using System.ComponentModel.DataAnnotations;
using TaskTracker.Domain.Enums;

namespace TaskTracker.WebMvc.Models
{
    public class CreateTaskModel
    {
        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public Status Status { get; set; }
    }
}
