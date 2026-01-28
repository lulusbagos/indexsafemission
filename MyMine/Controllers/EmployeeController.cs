using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NuGet.Common;
using RestSharp;
using System.Configuration;

namespace MyMine.Controllers
{
    public class EmployeeController : Controller
    {
        private IConfiguration configuration;
        public EmployeeController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            ViewData["ActiveRoleId"] = session!.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users!.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            ViewData["SessionData"] = session;
            return View();
        }

        [HttpGet("Employee/Gets/Page")]
        public IActionResult Gets(PagingData pagingData)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Employee/gets/page", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddQueryParameter("pageNumber", pagingData.PageNumber);
                request.AddQueryParameter("pageSize", pagingData.PageSize);
                request.AddQueryParameter("draw", pagingData.Draw);
                request.AddQueryParameter("search", pagingData.Search);
                request.AddQueryParameter("department", session!.Users!.Department);
                request.AddQueryParameter("companyId", session.Users.CompanyId ?? 0);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<EmployeeDto>>>>(result.ToString()!);
                return Ok(json!.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        public IActionResult Upload([FromForm] ParameterData parameterData)
        {
            ResponseData<EmployeeCard> response = new ResponseData<EmployeeCard>();
            try
            {
                Karyawan data = JsonConvert.DeserializeObject<Karyawan>(parameterData.Data)!;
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
                var request = new RestRequest($"/api/Attachment/Card/Upload", method: Method.Post);

                // Menambahkan header Authorization
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "multipart/form-data");
                request.AddParameter("data", parameterData.Data, ParameterType.GetOrPost);
                var fileBytes = ConvertToByteArray(file);
                request.AddFile("file", fileBytes, file.FileName, file.ContentType);
                request.AddParameter("fileFor", parameterData.FileFor, ParameterType.GetOrPost);

                var result = client.Execute<object>(request);
                response = JsonConvert.DeserializeObject<ResponseData<EmployeeCard>>(result.ToString()!)!;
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
            }
        }

        private byte[] ConvertToByteArray(IFormFile file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file), "File cannot be null.");
            }

            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    file.CopyTo(memoryStream);
                    return memoryStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error while converting the file to a byte array.", ex);
            }
        }

        [HttpGet("Employee/Get/Card/{nik}")]
        public IActionResult GetCard(string nik)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Employee/get/card/{nik}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            return Ok(result);
        }

        [HttpGet("Employee/Get/QR/{nik}")]
        public IActionResult GetQR(string nik)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Employee/get/qr/{nik}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            return Ok(result);
        }

        [HttpGet("Employee/Nik/{nik}")]
        public IActionResult GetFind(string nik)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/Employee/get/{nik}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            return Ok(result);
        }

        [HttpGet("Employee/File/ByFilename/{filename}")]
        public async Task<IActionResult> GetFile(string filename)
        {
            try
            {
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                RestClient client = new RestClient(baseUrl);
                var request = new RestRequest($"/api/Attachment/file/byfilename/{filename}", method: Method.Get);
                var result = await client.ExecuteAsync(request);

                // Melakukan request ke API untuk mendapatkan file
                var response = await client.ExecuteAsync(request);

                // Memastikan bahwa response berhasil
                if (response.IsSuccessful && response.RawBytes != null)
                {
                    // Menentukan content type dari file (misalnya gambar atau PDF)
                    //var contentType = response.Headers.FirstOrDefault(h => h.Name.Equals("Content-Type"))?.Value.ToString();
                    var fileExtension = Path.GetExtension(filename).ToLowerInvariant();
                    string contentType = fileExtension switch
                    {
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".png" => "image/png",
                        ".pdf" => "application/pdf",
                        _ => "application/octet-stream"
                    };

                    // Jika tipe konten tidak ada, tentukan default
                    if (string.IsNullOrEmpty(contentType))
                    {
                        contentType = "application/octet-stream";
                    }

                    // Mengembalikan file sebagai response
                    return File(response.RawBytes, contentType, filename);
                }

                return NotFound("File not found or failed to retrieve file from API.");
            }
            catch (Exception ex)
            {
                // Menangani error jika terjadi kesalahan
                return StatusCode(500, new { message = "An error occurred while processing the file.", error = ex.Message });
            }
        }

        [HttpPost("Employee/Mcu/Save")]
        public async Task<IActionResult> SaveMcu([FromBody] EmployeeMcuDto param)
        {
            try
            {
                //var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");

                ParameterSearch parameterSearch = new ParameterSearch();
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                var client = new RestClientHelper(baseUrl);
                //var request = new RestRequest($"/api/Employee/gets/find/{search}", method: Method.Get);
                var request = new RestRequest($"/api/Employee/mcu/save", method: Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(param);

                var result = client.Execute<object>(request);
                //var json = JsonConvert.DeserializeObject<ResponseData<List<EmployeeDto>>>(result.ToString()!)!;
                return Ok(result);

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

        [HttpGet("Employee/History/KTP/{ktp}")]
        public async Task<IActionResult> GetHistoryByKtp(string ktp)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;
            var client = new RestClientHelper(baseUrl);
            //var request = new RestRequest($"/api/Employee/gets/find/{search}", method: Method.Get);
            var request = new RestRequest($"/api/Employee/history/ktp/{ktp}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            //var json = JsonConvert.DeserializeObject<ResponseData<List<EmployeeDto>>>(result.ToString()!)!;
            return Ok(result);
        }
    }
}
