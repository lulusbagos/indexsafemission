using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;

namespace MyMine.Controllers
{
    public class WorkflowController : Controller
    {
        IConfiguration configuration;
        public WorkflowController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            ViewData["SessionData"] = session;
            ViewData["ActiveRoleId"] = session!.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users!.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            return View();
        }

        [HttpGet("Workflow/Gets")]
        public IActionResult Gets()
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Workflow/gets", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            return Ok(result);
        }

        [HttpGet("Workflow/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Workflow/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<Workflow>>>>(result.ToString());
            return Ok(json.Data);
        }

        [HttpPost]
        public IActionResult Save([FromBody] Workflow param)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0";
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                
                param.CreatedBy = session!.Users!.EmployeeId;
                param.CreatedAt = DateTime.Now;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Workflow/Create", method: Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(param);

                var result = client.Execute<object>(request);
                var response = new ResponseData<Workflow>
                {
                    Data = JsonConvert.DeserializeObject<Workflow>(result.ToString()),
                    Message = "",
                    Status = StatusCodes.Status200OK
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Workflow/Module/All")]
        public IActionResult GetListModule() { 
            List<object> modules = new List<object>();
            modules = Module.GetList();
            return Ok(modules );
        }

        [HttpGet("Workflow/StatusApproval/All")]
        public IActionResult GetListStatus()
        {
            List<object> modules = new List<object>();
            modules = StatusApproval.GetList();
            return Ok(modules);
        }


        [HttpGet("Workflow/Role/All")]
        public IActionResult GetsRole()
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Role", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<Roles>>>(result.ToString());
            return Ok(json);
        }
    }
}
