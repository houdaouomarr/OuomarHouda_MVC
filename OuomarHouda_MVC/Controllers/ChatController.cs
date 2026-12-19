using Microsoft.AspNetCore.Mvc;

namespace OuomarHouda_MVC.Controllers
{
    public class Chat : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
