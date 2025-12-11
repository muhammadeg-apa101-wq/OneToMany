using Microsoft.AspNetCore.Mvc;

namespace FiorelloFrontToBack.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
