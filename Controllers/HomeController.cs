using Microsoft.AspNetCore.Mvc;

namespace GNstyle_n.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}