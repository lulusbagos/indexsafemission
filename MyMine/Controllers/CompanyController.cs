using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Protocol;
using RestSharp;
using System.Configuration;
using System.Drawing.Printing;

namespace MyMine.Controllers
{
    public class CompanyController : Controller
    {
        IConfiguration configuration;
        public CompanyController(IConfiguration configuration)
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
            ViewData["Department"] = session.Users.FullName;
            ViewData["NIK"] = session.Users.EmployeeId;
            return View();
        }

        public IActionResult Gets()
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Company", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<Company>>>(result.ToString());
            return Ok(json);
        }

        [HttpGet("Company/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Company/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<Company>>>>(result.ToString());
            return Ok(json.Data);
        }
    }
}
