
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models;

namespace PersonalDashboard.Controllers
{
    public class TimerSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TimerSettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TimerSettings
        public async Task<IActionResult> Index()
        {
            return View(await _context.TimerSettings.ToListAsync());
        }

        // GET: TimerSettings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var timerSetting = await _context.TimerSettings
                .FirstOrDefaultAsync(t => t.TimerSettingID == id);

            if (timerSetting == null)
                return NotFound();

            return View(timerSetting);
        }

        // GET: TimerSettings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TimerSettings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TimerSetting timerSetting)
        {
            if (ModelState.IsValid)
            {
                _context.Add(timerSetting);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(timerSetting);
        }

        // GET: TimerSettings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var timerSetting = await _context.TimerSettings.FindAsync(id);

            if (timerSetting == null)
                return NotFound();

            return View(timerSetting);
        }

        // POST: TimerSettings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TimerSetting timerSetting)
        {
            if (id != timerSetting.TimerSettingID)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(timerSetting);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(timerSetting);
        }

        // GET: TimerSettings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var timerSetting = await _context.TimerSettings
                .FirstOrDefaultAsync(t => t.TimerSettingID == id);

            if (timerSetting == null)
                return NotFound();

            return View(timerSetting);
        }

        // POST: TimerSettings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var timerSetting = await _context.TimerSettings.FindAsync(id);

            if (timerSetting != null)
            {
                _context.TimerSettings.Remove(timerSetting);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}