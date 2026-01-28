using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class RiskManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
