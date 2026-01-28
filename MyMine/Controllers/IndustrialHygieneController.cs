using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class IndustrialHygieneController : Controller
    {
        private IConfiguration configuration;
        public IndustrialHygieneController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
