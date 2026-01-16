using Microsoft.AspNetCore.Mvc;

namespace SecondEmpty.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Name()
        {
            return View();
        }
    }
}
