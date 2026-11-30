using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models
{
    public class Shortcut
    {
        [Key]
        public int ShortcutID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string URL { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Icon { get; set; }

        public int DisplayOrder { get; set; }

        // Navigation properties
        public ICollection<TaskShortcut> TaskShortcuts { get; set; }
            = new List<TaskShortcut>();

        public ICollection<EventShortcut> EventShortcuts { get; set; }
            = new List<EventShortcut>();
    }
}