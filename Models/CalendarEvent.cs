using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models
{
    public class CalendarEvent
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        // Optional relationship to a task
        public int? TaskID { get; set; }

        public TaskItem? Task { get; set; }

        // Navigation property
        public ICollection<EventShortcut> EventShortcuts { get; set; }
            = new List<EventShortcut>();
    }
}