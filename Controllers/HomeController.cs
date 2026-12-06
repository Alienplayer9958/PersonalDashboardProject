using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;

namespace PersonalDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }



        public async Task<IActionResult> Dashboard(int? month, int? year)
        {
            int selectedMonth = month ?? DateTime.Today.Month;
            int selectedYear = year ?? DateTime.Today.Year;

            if (selectedMonth < 1 || selectedMonth > 12)
                selectedMonth = DateTime.Today.Month;

            DateTime firstDay = new DateTime(selectedYear, selectedMonth, 1);
            DateTime nextMonth = firstDay.AddMonths(1);

            var tasks = await _context.Tasks
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => t.DueDate)
                .ToListAsync();

            var calendarEvents = await _context.CalendarEvents
                .Where(e => e.StartDateTime < nextMonth &&
                            e.EndDateTime >= firstDay)
                .OrderBy(e => e.StartDateTime)
                .ToListAsync();

            var shortcuts = await _context.Shortcuts
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();

            var dashboard = new PersonalDashboard.Models.DashboardViewModel
            {
                Tasks = tasks,
                CalendarEvents = calendarEvents,
                Shortcuts = shortcuts,
                Month = selectedMonth,
                Year = selectedYear
            };

            if (dashboard == null)
            {
                throw new Exception("Dashboard ViewModel is null.");
            }

            return View(dashboard);
        }
    }
}