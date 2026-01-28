using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Common;
using RestSharp;
using System.Configuration;

namespace MyMine.Controllers
{
    public class ReportApprovalController : Controller
    {
        private IConfiguration configuration;
        public ReportApprovalController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string email = HttpContext.Session.GetString("Email") ?? "-";
            string fullName = HttpContext.Session.GetString("FullName") ?? "-";

            ViewData["ActiveRoleId"] = session!.ActiveRoleId!;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session!.Users!.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            ViewData["SessionData"] = session;
            return View();
        }

        [HttpGet("ReportApproval/Gets/Page")]
        public IActionResult Details(PagingData pagingData) {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                pagingData.RoleId = session!.ActiveRoleId;
                pagingData.RoleName = session.ActiveRoleName;
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/ReportApproval/gets/page", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddQueryParameter("pageNumber", pagingData.PageNumber);
                request.AddQueryParameter("pageSize", pagingData.PageSize);
                request.AddQueryParameter("draw", pagingData.Draw);
                request.AddQueryParameter("search", pagingData.Search);
                request.AddQueryParameter("reqRoleId", pagingData.ReqRoleId ?? 0);
                request.AddQueryParameter("createdCompanyId", pagingData.CreatedCompanyId ?? 0);
                request.AddQueryParameter("startDate", pagingData.StartDate ?? "");
                request.AddQueryParameter("endDate", pagingData.EndDate ?? "");


                if (session.Users != null)
                {
                    // Serialize the Users object to JSON and add as a query parameter
                    var usersJson = JsonConvert.SerializeObject(session.Users);
                    request.AddQueryParameter("session", usersJson);
                }

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<VwReportApproval>>>>(result.ToString()!);
                return Ok(json!.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Panggil API export-excel lewat RestClient
        [HttpPost("ReportApproval/Export/Excel")]
        public async Task<IActionResult> ExportExcel([FromBody] ParameterSearch search)
        {
            try
            {
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                RestClient client = new RestClient(baseUrl);

                var request = new RestRequest($"/api/ReportApproval/export/excel", Method.Post);
                request.AddJsonBody(search);
                var response = await client.ExecuteAsync(request);

                if (!response.IsSuccessful || response.RawBytes == null)
                    return BadRequest("Gagal export dari API");

                // return file excel ke UI
                return File(response.RawBytes,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"Export_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }
}
