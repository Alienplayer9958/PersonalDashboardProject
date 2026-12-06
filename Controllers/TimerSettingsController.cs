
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

        // GET: TimerSettings/GetPresets
        [HttpGet]
        public async Task<IActionResult> GetPresets()
        {
            var settings = await _context.TimerSettings
                .OrderByDescending(t => t.IsPreset)
                .ThenBy(t => t.Name)
                .Select(t => new
                {
                    t.TimerSettingID,
                    t.Name,
                    t.WorkDurationMinutes,
                    t.ShortBreakMinutes,
                    t.LongBreakMinutes,
                    t.IsPreset
                })
                .ToListAsync();

            return Json(settings);
        }

        // POST: TimerSettings/SavePreset
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePreset(
            [FromBody] TimerSetting timerSetting)
        {
            if (timerSetting == null)
                return BadRequest(new { message = "Invalid timer settings." });

            // A custom preset is always a new database record.
            timerSetting.TimerSettingID = 0;
            timerSetting.Name = timerSetting.Name?.Trim() ?? string.Empty;
            timerSetting.IsPreset = false;

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new
                {
                    message = string.Join(" ", errors)
                });
            }

            _context.TimerSettings.Add(timerSetting);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Timer preset saved.",
                timerSetting.TimerSettingID,
                timerSetting.Name,
                timerSetting.WorkDurationMinutes,
                timerSetting.ShortBreakMinutes,
                timerSetting.LongBreakMinutes,
                timerSetting.IsPreset
            });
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
        public async Task<IActionResult> Edit(
            int id, TimerSetting timerSetting)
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