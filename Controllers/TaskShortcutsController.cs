
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models;

namespace PersonalDashboard.Controllers
{
    public class TaskShortcutsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaskShortcutsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TaskShortcuts/Manage/5
        public async Task<IActionResult> Manage(int? id)
        {
            if (id == null)
                return NotFound();

            var task = await _context.Tasks
                .Include(t => t.TaskShortcuts)
                .FirstOrDefaultAsync(t => t.TaskID == id);

            if (task == null)
                return NotFound();

            var assignedShortcutIds = task.TaskShortcuts
                .Select(ts => ts.ShortcutID)
                .ToList();

            ViewBag.Task = task;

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

        // POST: TaskShortcuts/Manage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Manage(int taskId, List<int>? selectedShortcutIds)
        {
            selectedShortcutIds ??= new List<int>();
            
            var task = await _context.Tasks
                .Include(t => t.TaskShortcuts)
                .FirstOrDefaultAsync(t => t.TaskID == taskId);

            if (task == null)
                return NotFound();

            var validShortcutIds = await _context.Shortcuts
                .Where(s => selectedShortcutIds.Contains(s.ShortcutID))
                .Select(s => s.ShortcutID)
                .ToListAsync();

            // Remove associations no longer selected
            var removedAssociations = task.TaskShortcuts
                .Where(ts => !validShortcutIds.Contains(ts.ShortcutID))
                .ToList();

            _context.TaskShortcuts.RemoveRange(removedAssociations);

            // Add newly selected associations
            var existingShortcutIds = task.TaskShortcuts
                .Select(ts => ts.ShortcutID)
                .ToList();

            foreach (var shortcutId in validShortcutIds)
            {
                if (!existingShortcutIds.Contains(shortcutId))
                {
                    _context.TaskShortcuts.Add(new TaskShortcut
                    {
                        TaskID = taskId,
                        ShortcutID = shortcutId
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Tasks");
        }
    }
}