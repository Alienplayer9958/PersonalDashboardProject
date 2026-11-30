using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models
{
    public class TaskShortcut
    {
        public int TaskID { get; set; }

        public int ShortcutID { get; set; }

        // Navigation properties
        public TaskItem Task { get; set; } = null!;

        public Shortcut Shortcut { get; set; } = null!;
    }
}