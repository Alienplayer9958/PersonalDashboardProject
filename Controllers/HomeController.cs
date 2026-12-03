using Microsoft.AspNetCore.Mvc;

namespace PersonalDashboard.Controllers
{
    public class HomeController : Controller
    {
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