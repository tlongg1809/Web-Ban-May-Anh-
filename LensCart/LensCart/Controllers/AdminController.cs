using Microsoft.AspNetCore.Mvc;

namespace LensCart.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
