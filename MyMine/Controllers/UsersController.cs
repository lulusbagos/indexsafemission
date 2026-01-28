using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System.Configuration;
using CoreApp.Helper;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using CoreApp.DTO;
using CoreApp.Models;
using Newtonsoft.Json;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace MyMine.Controllers
{
    public class UsersController : Controller
    {
        IConfiguration configuration;
        public UsersController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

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

        public IActionResult Gets()
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;
            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Users", method: Method.Get);
            // Menambahkan header Authorization dengan Bearer Token
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<Users>>>(result.ToString());
            return Ok(json);
        }

        [HttpGet("Users/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Users/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);

            var result = client.Execute<object>(request);
            if (result != null)
            {
                var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<UserRoleDto>>>>(result.ToString());
                return Ok(json.Data);
            }

            return BadRequest();
        }

        [HttpPost("Users/Profile/Change")]
        public async Task<IActionResult> ProfileChange([FromForm] ParameterData parameterData)
        {
            ResponseData<Users> response = new ResponseData<Users>();
            FileService fileService = new FileService();
            try
            {
                Users data = JsonConvert.DeserializeObject<Users>(parameterData.Data)!;
                if (data == null)
                {
                    return BadRequest("Invalid data format.");
                }
                var file = parameterData.File;
                // Pastikan file dan data ada
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded.");
                }

                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Users/profile/photo/change", method: Method.Post);

                // Menambahkan header Authorization
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "multipart/form-data");
                request.AddParameter("data", parameterData.Data, ParameterType.GetOrPost);

                var fileBytes = fileService.ConvertToByteArray(file);
                request.AddFile("file", fileBytes, file.FileName, file.ContentType);

                var result = client.Execute<object>(request);
                response = JsonConvert.DeserializeObject<ResponseData<Users>>(result.ToString()!)!;

                var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                Users users = response.Data!;
                session.Users!.ProfilePhoto = users.ProfilePhoto;
                SessionHelper.SetObjectAsJson(HttpContext.Session, "UserSession", session);
                if (response.Status == StatusCodes.Status200OK)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseData<object>
                {
                    Data = null,
                    Status = StatusCodes.Status400BadRequest,
                    Message = $"{ex.Message}, {ex.InnerException}",
                });
                throw;
            }
        }
    }
}
