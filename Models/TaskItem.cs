
using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models
{
    public class TaskItem
    {
        [Key]
        public int TaskID { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }

        // Navigation properties
        public ICollection<CalendarEvent> CalendarEvents { get; set; }
            = new List<CalendarEvent>();

        public ICollection<TaskShortcut> TaskShortcuts { get; set; }
            = new List<TaskShortcut>();
    }
}