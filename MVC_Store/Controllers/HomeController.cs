using Microsoft.AspNetCore.Mvc;

namespace MVC_Store.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
