using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;

namespace MyMine.Controllers
{
    public class NotificationController : Controller
    {
        private IConfiguration configuration;
        public NotificationController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("Notification/Gets/Take/{limits}")]
        public IActionResult Gets(int limits)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                var p = new ParameterNotification();
                p.Limit = limits;
                p.RoleId = session.ActiveRoleId;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Notification/gets/limit", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(p);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<List<Notification>>>(result.ToString());
                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpPost("Notification/Create")]
        public IActionResult Create([FromBody] Notification param)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value;
            //param.Title = $"{param.Module} need approval";
            param.IsRead = false;
            param.Module = param.Module;
            param.ReqAppovalId = param.ReqAppovalId;
            param.RoleId = param.RoleId;
            param.PriorityType = NotificationPriority.NORMAL;
            param.CreatedBy = session!.Users!.EmployeeId;
            param.CreatedName = session!.Users!.FullName;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Notification", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(param);
            var result = client.Execute<object>(request);

            return Ok(result);
        }

        [HttpPost("Notification/ChangeRead/ById")]
        public IActionResult ChangeRead([FromBody] Notification param)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value;
            param.IsRead = false;
            param.ReadBy = session!.Users!.EmployeeId;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Notification/changeread/byid/{param.Id}", method: Method.Put);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(param);
            var result = client.Execute<object>(request);

            return Ok(result);
        }
    }
}
