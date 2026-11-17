using Microsoft.AspNetCore.Mvc;

namespace INKLORE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}