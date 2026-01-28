using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class AccidentManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
