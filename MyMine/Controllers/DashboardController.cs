using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using System.Configuration;

namespace MyMine.Controllers
{
    public class DashboardController : Controller
    {
        private IConfiguration configuration;
        public DashboardController(IConfiguration configuration)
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

        [HttpPost("Dashboard/Permit/Count")]
        public IActionResult GetPermitCount([FromBody] ParameterRequest parameter)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/count", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(parameter);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<CountDTO>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost]
        public IActionResult GetPermitSummaryRequest([FromBody] ParameterSearch parameter)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Dashboard/Gets/PermitSummaryRequest", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("year", parameter.Year ?? 2025);
            request.AddQueryParameter("roleId", session!.ActiveRoleId ?? 2);
            request.AddQueryParameter("deptId", session!.ActiveDepartmentId ?? 0);
            request.AddQueryParameter("companyId", session!.ActiveCompanyId ?? 1);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<PermitSummary>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost]
        public IActionResult GetPermitSummaryPrinted([FromBody] ParameterSearch parameter)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Dashboard/Gets/PermitSummaryPrinted", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("Year", parameter.Year ?? 2025);
            request.AddQueryParameter("roleId", session!.ActiveRoleId ?? 2);
            request.AddQueryParameter("deptId", session!.ActiveDepartmentId ?? 0);
            request.AddQueryParameter("companyId", session!.ActiveCompanyId ?? 1);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<PermitSummary>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost]
        public IActionResult GetPermitSummaryType([FromBody] ParameterSearch parameter)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Dashboard/Gets/PermitSummaryType", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("Year", parameter.Year ?? 2025);
            request.AddQueryParameter("roleId", session!.ActiveRoleId ?? 2);
            request.AddQueryParameter("deptId", session!.ActiveDepartmentId ?? 0);
            request.AddQueryParameter("companyId", session!.ActiveCompanyId ?? 1);

            var result = client.Execute<object>(request);
            // var json = JsonConvert.DeserializeObject<ResponseData<List<PermitSummaryType>>>(result.ToString()!)!;
            return Ok(result);
        }

        [HttpPost("Dashboard/Permit/Latest")]
        public IActionResult GetPermitLates([FromBody] ParameterRequest parameter)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/gets/latest", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(parameter);

            var result = client.Execute<object>(request);
            return Ok(result);
        }
    }
}
