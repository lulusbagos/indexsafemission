using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class DocumentManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
