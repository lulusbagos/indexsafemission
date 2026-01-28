using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyMine.Controllers
{
    public class ScanQRController : Controller
    {
        public IActionResult Index()
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users!.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            ViewData["SessionData"] = session;
            return View();
        }
    }
}
