using Microsoft.AspNetCore.Mvc;

namespace OuomarHouda_MVC.Controllers
{
    public class JournalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
