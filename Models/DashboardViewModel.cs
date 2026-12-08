using System;
using System.Collections.Generic;

namespace PersonalDashboard.Models
{
    public class DashboardViewModel
    {
        public List<TaskItem> Tasks { get; set; } = new();

        public List<CalendarEvent> CalendarEvents { get; set; } = new();

        public List<Shortcut> Shortcuts { get; set; } = new();

        public int Month { get; set; }

        public int Year { get; set; }
    }
}