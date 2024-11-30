using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class UserController : Controller
    {
        public IActionResult UIndex()
        {
            return View();
        }
    }
}
