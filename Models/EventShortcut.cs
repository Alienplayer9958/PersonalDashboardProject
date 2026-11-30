namespace PersonalDashboard.Models
{
    public class EventShortcut
    {
        public int EventID { get; set; }

        public int ShortcutID { get; set; }

        // Navigation properties
        public CalendarEvent CalendarEvent { get; set; } = null!;

        public Shortcut Shortcut { get; set; } = null!;
    }
}