using Microsoft.AspNetCore.Mvc;

namespace PersonalDashboard.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Alainna()
        {
            return View();
        }

        public IActionResult Kathryn()
        {
            return View();
        }
    }
}