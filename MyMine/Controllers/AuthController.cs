using CoreApp.Helper;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using RestSharp;
using System.Configuration;
using CoreApp.DTO;
using NuGet.Common;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using CoreApp.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace MyMine.Controllers
{
    public class AuthController : Controller
    {
        IConfiguration configuration;
        public AuthController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            /*return View();*/
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Go([FromBody] LoginRequest loginRequest)
        {
            try
            {
                // membaca rest api
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/Auth", method: Method.Post);
                // mamasukkan body parameter
                request.AddBody(loginRequest);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<UserSession>>(result.ToString()!);
                if (json!.Status == 200)
                {
                    var userData = new
                    {
                        Email = loginRequest.Email.ToString(),
                        FullName = json.Data!.Users!.FullName!.ToString(),
                        Token = json.Token!.ToString(),
                    };
                    UserSession userSession = new UserSession();
                    userSession = json.Data;

                    // Menyimpan data ke session
                    HttpContext.Session.SetString("Email", userData.Email);
                    HttpContext.Session.SetString("FullName", userData.FullName);
                    HttpContext.Session.SetString("Token", userData.Token);
                    SessionHelper.SetObjectAsJson(HttpContext.Session, "UserSession", userSession);
                    // Simpan ke Cookies
                    Response.Cookies.Append("Email", userData.Email, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(2), // expire 2 hari
                        HttpOnly = true, // biar tidak bisa diakses dari JS
                        IsEssential = true
                    });

                    Response.Cookies.Append("FullName", userData.FullName, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(2),
                        HttpOnly = true,
                        IsEssential = true
                    });

                    Response.Cookies.Append("Token", userData.Token, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(2),
                        HttpOnly = true,
                        IsEssential = true
                    });
                    CookieHelper.SetObject(Response, "UserSession", userSession, 10); // expire 2 hari
                    return Ok(result);
                }
                else
                {
                    return BadRequest(json);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // Logout
        public async Task<IActionResult> Logout()
        {
            // Hapus session
            HttpContext.Session.Clear();

            // await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Hapus custom cookie
            CookieHelper.Remove(Response, "UserSession");

            // Arahkan kembali ke halaman login
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult ChangePassword([FromBody] UserRequestDto param) {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            param.EmployeeId = session.Users.EmployeeId;

            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Auth/password/change", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(param);

            var result = client.Execute<object>(request);
            return Ok(result);
        }
    }
}
