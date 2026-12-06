
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models;

namespace PersonalDashboard.Controllers
{
    public class ShortcutsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShortcutsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Shortcuts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Shortcuts
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync());
        }

        // GET: Shortcuts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var shortcut = await _context.Shortcuts
                .FirstOrDefaultAsync(s => s.ShortcutID == id);

            if (shortcut == null)
                return NotFound();

            return View(shortcut);
        }

        // GET: Shortcuts/Create
        public IActionResult Create(int? displayOrder)
        {
            var shortcut = new Shortcut
            {
                DisplayOrder = displayOrder ?? 1
            };

            return View(shortcut);
        }

        // POST: Shortcuts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Shortcut shortcut)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shortcut);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(shortcut);
        }

        // GET: Shortcuts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var shortcut = await _context.Shortcuts.FindAsync(id);

            if (shortcut == null)
                return NotFound();

            return View(shortcut);
        }

        // POST: Shortcuts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Shortcut shortcut)
        {
            if (id != shortcut.ShortcutID)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(shortcut);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(shortcut);
        }

        // GET: Shortcuts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var shortcut = await _context.Shortcuts
                .FirstOrDefaultAsync(s => s.ShortcutID == id);

            if (shortcut == null)
                return NotFound();

            return View(shortcut);
        }

        // POST: Shortcuts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shortcut = await _context.Shortcuts.FindAsync(id);

            if (shortcut != null)
            {
                _context.Shortcuts.Remove(shortcut);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}