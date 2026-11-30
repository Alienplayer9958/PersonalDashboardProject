
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models;

namespace PersonalDashboard.Controllers
{
    public class EventShortcutsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventShortcutsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EventShortcuts/Manage/5
        public async Task<IActionResult> Manage(int? id)
        {
            if (id == null)
                return NotFound();

            var calendarEvent = await _context.CalendarEvents
                .Include(e => e.EventShortcuts)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (calendarEvent == null)
                return NotFound();

            var assignedShortcutIds = calendarEvent.EventShortcuts
                .Select(es => es.ShortcutID)
                .ToList();

            ViewBag.CalendarEvent = calendarEvent;

            ViewBag.Shortcuts = await _context.Shortcuts
                .OrderBy(s => s.DisplayOrder)
                .Select(s => new SelectListItem
                {
                    Value = s.ShortcutID.ToString(),
                    Text = s.Name,
                    Selected = assignedShortcutIds.Contains(s.ShortcutID)
                })
                .ToListAsync();

            return View();
        }

        // POST: EventShortcuts/Manage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Manage(int eventId, List<int>? selectedShortcutIds)
        {
            selectedShortcutIds ??= new List<int>();
            var calendarEvent = await _context.CalendarEvents
                .Include(e => e.EventShortcuts)
                .FirstOrDefaultAsync(e => e.EventID == eventId);

            if (calendarEvent == null)
                return NotFound();

            var validShortcutIds = await _context.Shortcuts
                .Where(s => selectedShortcutIds.Contains(s.ShortcutID))
                .Select(s => s.ShortcutID)
                .ToListAsync();

            // Remove associations that are no longer selected
            var removedAssociations = calendarEvent.EventShortcuts
                .Where(es => !validShortcutIds.Contains(es.ShortcutID))
                .ToList();

            _context.EventShortcuts.RemoveRange(removedAssociations);

            // Add newly selected associations
            var existingShortcutIds = calendarEvent.EventShortcuts
                .Select(es => es.ShortcutID)
                .ToList();

            foreach (var shortcutId in validShortcutIds)
            {
                if (!existingShortcutIds.Contains(shortcutId))
                {
                    _context.EventShortcuts.Add(new EventShortcut
                    {
                        EventID = eventId,
                        ShortcutID = shortcutId
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "CalendarEvents");
        }
    }
}