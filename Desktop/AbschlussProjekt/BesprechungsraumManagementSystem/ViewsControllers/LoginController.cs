using Microsoft.AspNetCore.Mvc;

namespace BesprechungsraumManagementSystem.ViewsControllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }
    }
}
