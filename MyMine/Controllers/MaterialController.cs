using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class MaterialController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
