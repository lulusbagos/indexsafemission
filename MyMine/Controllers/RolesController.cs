using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;

namespace MyMine.Controllers
{
    public class RolesController : Controller
    {
        IConfiguration configuration;
        public RolesController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["SessionData"] = session;
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            return View();
        }

        [HttpGet("Roles/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Role/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);

            var result = client.Execute<object>(request);
            if (result != null)
            {
                var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<Roles>>>>(result.ToString());
                return Ok(json.Data);
            }

            return BadRequest();
        }
    }
}
