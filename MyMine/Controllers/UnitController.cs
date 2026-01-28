using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class UnitController : Controller
    {
        IConfiguration configuration;
        public UnitController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public IActionResult Index()
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["NIK"] = session.Users.EmployeeId;

            return View();
        }
    }
}
