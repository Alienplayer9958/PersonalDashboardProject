
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models;

namespace PersonalDashboard.Controllers
{
    public class CalendarEventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CalendarEventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CalendarEvents
        public async Task<IActionResult> Index()
        {
            var events = await _context.CalendarEvents
                .Include(e => e.Task)
                .OrderBy(e => e.StartDateTime)
                .ToListAsync();

            return View(events);
        }

        // GET: CalendarEvents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var calendarEvent = await _context.CalendarEvents
                .Include(e => e.Task)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (calendarEvent == null)
                return NotFound();

            return View(calendarEvent);
        }

        // GET: CalendarEvents/Create
        public async Task<IActionResult> Create()
        {
            await PopulateTasks();
            return View();
        }

        // POST: CalendarEvents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CalendarEvent calendarEvent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(calendarEvent);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await PopulateTasks(calendarEvent.TaskID);
            return View(calendarEvent);
        }

        // GET: CalendarEvents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var calendarEvent = await _context.CalendarEvents.FindAsync(id);

            if (calendarEvent == null)
                return NotFound();

            await PopulateTasks(calendarEvent.TaskID);
            return View(calendarEvent);
        }

        // POST: CalendarEvents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CalendarEvent calendarEvent)
        {
            if (id != calendarEvent.EventID)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(calendarEvent);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await PopulateTasks(calendarEvent.TaskID);
            return View(calendarEvent);
        }

        // GET: CalendarEvents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var calendarEvent = await _context.CalendarEvents
                .Include(e => e.Task)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (calendarEvent == null)
                return NotFound();

            return View(calendarEvent);
        }

        // POST: CalendarEvents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var calendarEvent = await _context.CalendarEvents.FindAsync(id);

            if (calendarEvent != null)
            {
                _context.CalendarEvents.Remove(calendarEvent);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load tasks for the task dropdown
        private async Task PopulateTasks(int? selectedTaskId = null)
        {
            var tasks = await _context.Tasks
                .OrderBy(t => t.Title)
                .ToListAsync();

            ViewBag.TaskID = new SelectList(
                tasks,
                "TaskID",
                "Title",
                selectedTaskId
            );
        }
    }
}