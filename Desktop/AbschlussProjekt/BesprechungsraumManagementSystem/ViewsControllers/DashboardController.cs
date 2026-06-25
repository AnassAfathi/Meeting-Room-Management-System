using Microsoft.AspNetCore.Mvc;

namespace BesprechungsraumManagementSystem.ViewsControllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View("Dashboard");
        }
    }
}
