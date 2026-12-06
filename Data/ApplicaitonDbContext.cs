using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Models;

namespace PersonalDashboard.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        public DbSet<Shortcut> Shortcuts { get; set; }

        public DbSet<CalendarEvent> CalendarEvents { get; set; }

        public DbSet<TimerSetting> TimerSettings { get; set; }

        public DbSet<TaskShortcut> TaskShortcuts { get; set; }

        public DbSet<EventShortcut> EventShortcuts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set database table names to match the ERD
            modelBuilder.Entity<TaskItem>().ToTable("TASK");
            modelBuilder.Entity<Shortcut>().ToTable("SHORTCUT");
            modelBuilder.Entity<CalendarEvent>().ToTable("CALENDAR_EVENT");
            modelBuilder.Entity<TimerSetting>().ToTable("TIMER_SETTING");
            modelBuilder.Entity<TaskShortcut>().ToTable("TASK_SHORTCUT");
            modelBuilder.Entity<EventShortcut>().ToTable("EVENT_SHORTCUT");

            // Sample task data
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    TaskID = 1,
                    Title = "Do math homework",
                    Description = "Pages 100-124, show work and write cleanly",
                    DueDate = new DateTime(2026, 11, 21),
                    IsCompleted = true
                },
                new TaskItem
                {
                    TaskID = 2,
                    Title = "Clean room",
                    Description = "Pick up trash, vacuum, dust, and wash clothes",
                    DueDate = new DateTime(2026, 11, 25),
                    IsCompleted = false
                }
            );

            // Sample shortcut data
            modelBuilder.Entity<Shortcut>().HasData(
                new Shortcut
                {
                    ShortcutID = 1,
                    Name = "Math Help",
                    URL = "https://www.khanacademy.org/math/algebra-basics",
                    Icon = "Shortcut1.jpg",
                    DisplayOrder = 1
                },
                new Shortcut
                {
                    ShortcutID = 2,
                    Name = "Youtube",
                    URL = "https://www.youtube.com/",
                    Icon = "Shortcut6.jpg",
                    DisplayOrder = 6
                },
                new Shortcut
                {
                    ShortcutID = 3,
                    Name = "Games",
                    URL = "https://www.coolmathgames.com/",
                    Icon = "Shortcut4.jpg",
                    DisplayOrder = 11
                }
            );

            // Sample calendar event data
            modelBuilder.Entity<CalendarEvent>().HasData(
                new CalendarEvent
                {
                    EventID = 1,
                    Title = "Do math homework",
                    Description = "Pages 100-124, show work and write cleanly",
                    StartDateTime = new DateTime(2026, 11, 15, 0, 0, 0),
                    EndDateTime = new DateTime(2026, 11, 21, 23, 59, 0),
                    TaskID = 1
                },
                new CalendarEvent
                {
                    EventID = 2,
                    Title = "Math Test",
                    Description = "Test is on last weeks homework and unit",
                    StartDateTime = new DateTime(2026, 11, 25, 13, 0, 0),
                    EndDateTime = new DateTime(2026, 11, 25, 15, 0, 0),
                    TaskID = null
                }
            );


            // Sample timer settings
            modelBuilder.Entity<TimerSetting>().HasData(
                new TimerSetting
                {
                    TimerSettingID = 1,
                    Name = "Focused Study",
                    WorkDurationMinutes = 40,
                    ShortBreakMinutes = 10,
                    LongBreakMinutes = 20,
                    IsPreset = true
                },
                new TimerSetting
                {
                    TimerSettingID = 2,
                    Name = "Standard",
                    WorkDurationMinutes = 60,
                    ShortBreakMinutes = 15,
                    LongBreakMinutes = 30,
                    IsPreset = true
                }
            );

            // Sample task-shortcut relationships
            modelBuilder.Entity<TaskShortcut>().HasData(
                new TaskShortcut
                {
                    TaskID = 1,
                    ShortcutID = 1
                },
                new TaskShortcut
                {
                    TaskID = 2,
                    ShortcutID = 2
                }
            );

            // Sample event-shortcut relationships
            modelBuilder.Entity<EventShortcut>().HasData(
                new EventShortcut
                {
                    EventID = 2,
                    ShortcutID = 1
                }
            );



            // TaskShortcut: composite primary key
            modelBuilder.Entity<TaskShortcut>()
                .HasKey(ts => new { ts.TaskID, ts.ShortcutID });

            // EventShortcut: composite primary key
            modelBuilder.Entity<EventShortcut>()
                .HasKey(es => new { es.EventID, es.ShortcutID });

            // Task-to-CalendarEvent relationship
            modelBuilder.Entity<CalendarEvent>()
                .HasOne(e => e.Task)
                .WithMany(t => t.CalendarEvents)
                .HasForeignKey(e => e.TaskID)
                .OnDelete(DeleteBehavior.SetNull);

            // TaskShortcut relationships
            modelBuilder.Entity<TaskShortcut>()
                .HasOne(ts => ts.Task)
                .WithMany(t => t.TaskShortcuts)
                .HasForeignKey(ts => ts.TaskID);

            modelBuilder.Entity<TaskShortcut>()
                .HasOne(ts => ts.Shortcut)
                .WithMany(s => s.TaskShortcuts)
                .HasForeignKey(ts => ts.ShortcutID);

            // EventShortcut relationships
            modelBuilder.Entity<EventShortcut>()
                .HasOne(es => es.CalendarEvent)
                .WithMany(e => e.EventShortcuts)
                .HasForeignKey(es => es.EventID);

            modelBuilder.Entity<EventShortcut>()
                .HasOne(es => es.Shortcut)
                .WithMany(s => s.EventShortcuts)
                .HasForeignKey(es => es.ShortcutID);
        }
    }
}