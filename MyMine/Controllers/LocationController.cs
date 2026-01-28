using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using MyMine.Models;
using Newtonsoft.Json;
using RestSharp;

namespace MyMine.Controllers
{
    public class LocationController : Controller
    {
        IConfiguration configuration;
        public LocationController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["SessionData"] = session;
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users!.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            return View();
        }

        public IActionResult Gets()
        {
            try
            {
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/Location", method: Method.Get);
                // Menambahkan header Authorization dengan Bearer Token
                request.AddHeader("Authorization", "Bearer " + token);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<List<Location>>>(result.ToString()!);
                return Ok(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return View("Error");
            }
        }

        [HttpGet("Location/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Location/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<Location>>>>(result.ToString()!);
            return Ok(json!.Data);
        }
    }
}
