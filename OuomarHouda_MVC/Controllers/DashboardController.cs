using Microsoft.AspNetCore.Mvc;

namespace OuomarHouda_MVC.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
