using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class LogbookWasteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
