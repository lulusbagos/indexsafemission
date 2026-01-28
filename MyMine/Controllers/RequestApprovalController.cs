using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace MyMine.Controllers
{
    public class RequestApprovalController : Controller
    {
        private IConfiguration configuration;
        public RequestApprovalController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            //var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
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

        [HttpGet("RequestApproval/Detail/{id}")]
        public IActionResult Detail(int id)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                if (id > 0)
                {
                    string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                    string baseUrl = configuration.GetSection("baseUrl").Value!;

                    var client = new RestClientHelper(baseUrl);
                    var request = new RestRequest($"/api/RequestApproval/{id}", method: Method.Get);
                    request.AddHeader("Authorization", "Bearer " + token);

                    var result = client.Execute<object>(request);
                    var json = JsonConvert.DeserializeObject<ResponseData<object>>(result.ToString()!);
                    var response = JsonConvert.DeserializeObject<RequestResponse<RequestApprovalDto, Permit, List<PermitDoc>, EmployeeMcu>>(json!.Data!.ToString()!);

                    Notification param = new Notification();
                    param.ReqAppovalId = response!.Request!.RequestApprovalId;
                    param.IsRead = true;
                    param.ReadBy = session!.Users!.EmployeeId;

                    /*var request2 = new RestRequest($"/api/Notification/changeread/byreq/{response.Request.RequestApprovalId}", method: Method.Put);
                    request2.AddHeader("Authorization", "Bearer " + token);
                    request2.AddJsonBody(param);
                    var result2 = client.Execute<object>(request2);*/

                    ViewData["SessionData"] = session;
                    ViewData["RequestData"] = response;
                    ViewData["title"] = $"Request {Tools.CapitalizeWords(response!.Request!.Module!.ToLower())}";
                    ViewData["ActiveRoleId"] = session.ActiveRoleId;
                    ViewData["ActiveRoleName"] = session.ActiveRoleName;
                    ViewData["Email"] = session.Users.Email;
                    ViewData["FullName"] = session.Users.FullName;
                    ViewData["Department"] = session.Users.Department;
                    ViewData["NIK"] = session.Users.EmployeeId;
                }

                // mengambil session
                ViewData["ActiveRoleId"] = session!.ActiveRoleId;
                ViewData["ActiveRoleName"] = session.ActiveRoleName;
                ViewData["Email"] = session.Users!.Email;
                ViewData["FullName"] = session.Users.FullName;
                ViewData["Department"] = session.Users.Department;
                ViewData["NIK"] = session.Users.EmployeeId;
                return View();
            }
            catch (Exception)
            {
                return View("Error");
            }
            
        }

        [HttpGet("RequestApproval/DetailCommissioning/{id}")]
        public IActionResult DetailCommissioning(int id)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            try
            {
                if (id > 0)
                {
                    string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                    string baseUrl = configuration.GetSection("baseUrl").Value!;

                    var client = new RestClientHelper(baseUrl);
                    var request = new RestRequest($"/api/RequestApproval/{id}", method: Method.Get);
                    request.AddHeader("Authorization", "Bearer " + token);

                    var result = client.Execute<object>(request);
                    var json = JsonConvert.DeserializeObject<ResponseData<object>>(result.ToString()!);
                    var response = JsonConvert.DeserializeObject<RequestResponse<RequestApprovalDto, Commissioning, List<CommissioningDoc>, List<CommissioningInspector>>>(json!.Data!.ToString()!);

                    ViewData["SessionData"] = session;
                    ViewData["RequestData"] = response;
                    ViewData["title"] = $"Request {Tools.CapitalizeWords(response!.Request!.Module!.ToLower())}";
                    ViewData["ActiveRoleId"] = session!.ActiveRoleId;
                    ViewData["ActiveRoleName"] = session.ActiveRoleName;
                    ViewData["Email"] = session.Users!.Email;
                    ViewData["FullName"] = session.Users.FullName;
                    ViewData["Department"] = session.Users.Department;
                    ViewData["NIK"] = session.Users.EmployeeId;
                }
            }
            catch (Exception)
            {
                return View("Error");
            }
            return View();
        }

        [HttpGet("RequestApproval/DetailSpecialPermit/{id}")]
        public IActionResult DetailSpecialPermit(int id)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            try
            {
                if (id > 0)
                {
                    string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                    string baseUrl = configuration.GetSection("baseUrl").Value!;

                    var client = new RestClientHelper(baseUrl);
                    var request = new RestRequest($"/api/RequestApproval/{id}", method: Method.Get);
                    request.AddHeader("Authorization", "Bearer " + token);

                    var result = client.Execute<object>(request);
                    var json = JsonConvert.DeserializeObject<ResponseData<object>>(result.ToString()!);
                    var response = JsonConvert.DeserializeObject<RequestResponse<RequestApprovalDto, SpecialPermit, List<SpecialPermitDoc>, dynamic>>(json!.Data!.ToString()!);

                    // cara 1
                    /*response!.Others = new
                    {
                        Questions = JsonConvert.DeserializeObject<List<RequirementsJobQuetion>>(response.Others!["questions"].ToString()),
                        Answers = JsonConvert.DeserializeObject<List<RequirementsJobAnswer>>(response.Others["answers"].ToString()),
                    };*/

                    // cara 2 lebih rapi
                    var questions = ((JArray)response!.Others!["questions"]!).ToObject<List<RequirementsJobQuetion>>();
                    var answers = ((JArray)response.Others["answers"]!).ToObject<List<RequirementsJobAnswer>>();

                    response.Others = new
                    {
                        Questions = questions,
                        Answers = answers
                    };

                    ViewData["SessionData"] = session;
                    ViewData["RequestData"] = response;
                    ViewData["title"] = $"Request {Tools.CapitalizeWords(response!.Request!.Module!.ToLower())}";
                    ViewData["ActiveRoleId"] = session!.ActiveRoleId;
                    ViewData["ActiveRoleName"] = session.ActiveRoleName;
                    ViewData["Email"] = session.Users!.Email;
                    ViewData["FullName"] = session.Users.FullName;
                    ViewData["Department"] = session.Users.Department;
                    ViewData["NIK"] = session.Users.EmployeeId;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Special Permit Error: {ex.ToString()}");
                return View("Error");
            }
            return View();
        }

        [HttpGet("RequestApproval/Gets/Page")]
        public IActionResult GetsPage(PagingData pagingData)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                pagingData.RoleId = session!.ActiveRoleId;
                pagingData.RoleName = session.ActiveRoleName;
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;                

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/RequestApproval/gets/page", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddQueryParameter("pageNumber", pagingData.PageNumber);
                request.AddQueryParameter("pageSize", pagingData.PageSize);
                request.AddQueryParameter("draw", pagingData.Draw);
                request.AddQueryParameter("search", pagingData.Search);
                request.AddQueryParameter("roleId", pagingData.RoleId ?? 0);
                request.AddQueryParameter("reqStatus", pagingData.ReqStatus ?? "");

                if (session.Users != null)
                {
                    // Serialize the Users object to JSON and add as a query parameter
                    var usersJson = JsonConvert.SerializeObject(session.Users);
                    request.AddQueryParameter("session", usersJson);
                }                

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<RequestApprovalDto>>>>(result.ToString()!);
                return Ok(json!.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("RequestApproval/Gets/ByReq/{reqId}")]
        public IActionResult GetsByReqId(string reqId)
        {
            try
            {
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/RequestApproval/gets/reqid/{reqId}", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<List<RequestApprovalDto>>>(result.ToString()!);
                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("RequestApproval/Request/Create/{id}")]
        public IActionResult CreateRequest(int id, [FromBody] ParameterRequest param)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            List<int> listRoleId = new List<int>();
            session!.Roles!.ForEach(role =>
            {
                listRoleId.Add(role.Id);
            });

            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            ParameterRequest parameter = new ParameterRequest();
            parameter.DocId = id;
            parameter.DocIdString = param.DocIdString;
            parameter.ReqId = param.ReqId;
            parameter.Module = param.Module;
            parameter.Nomor = param.Nomor;
            parameter.ReqStatus = param.RequestStatus;
            parameter.Notes = param.Notes;
            parameter.EmployeeId = param.EmployeeId;
            parameter.Department = param.Department;
            parameter.RoleId = session.ActiveRoleId;
            parameter.ActionBy = session.Users!.EmployeeId;
            parameter.ActionByName = session.Users.FullName;
            parameter.CreatedCompanyId = session.ActiveCompanyId;
            parameter.CreatedDepartmentId = session.ActiveDepartmentId;
            parameter.RevisionToRoleId = param.RevisionToRoleId;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/RequestApproval/request/create", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(parameter);

            var result = client.Execute<object>(request);

            return Ok(result);
        }

        [HttpGet("RequestApproval/Gets/ByRole")]
        public IActionResult GetsByRole()
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                ParameterRequest parameter = new ParameterRequest();
                parameter.RoleId = session!.ActiveRoleId;
                parameter.Department = session.Users!.Department;
                parameter.SessionId = session.Users.Id;

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/RequestApproval/gets/byrole", method: Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(parameter);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<List<RequestApprovalDto>>>(result.ToString()!);
                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("RequestApproval/Request/Create/Many")]
        public IActionResult CreateRequestMany([FromBody] List<int> ids)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/RequestApproval/request/create/many", method: Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(ids);

                var result = client.Execute<object>(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("RequestApproval/Card/{nik}")]
        public IActionResult GetCard(string nik)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/RequestApproval/card/{nik}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<EmployeeCard>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpGet("RequestApproval/UpdatePrinted/{id}")]
        public IActionResult UpdatePrinted(int id)
        {
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/RequestApproval/updateprinted/{id}", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(session!);

            var result = client.Execute<object>(request);
            return Ok(result);
        }
    }
}
