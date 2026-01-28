using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using MyMine.Models;
using Newtonsoft.Json;
using NuGet.Common;
using RestSharp;
using System.IO;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyMine.Controllers
{
    public class MinePermitController : Controller
    {
        private IConfiguration configuration;
        public MinePermitController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            //var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            // Ambil cookies
            var userSession = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            ViewData["SessionData"] = userSession;
            ViewData["ActiveRoleId"] = userSession!.ActiveRoleId; //session.ActiveRoleId;
            ViewData["ActiveRoleName"] = userSession!.ActiveRoleName;
            ViewData["Email"] = userSession!.Users!.Email;
            ViewData["FullName"] = userSession.Users.FullName;
            ViewData["Department"] = userSession.Users.Department;
            ViewData["NIK"] = userSession.Users.EmployeeId;
            return View();
        }

        public IActionResult Create()
        {
            //var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var userSession = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Company/contractor/gets/{userSession!.Users!.CompanyId}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<List<UserAccess>>(result.ToString()!)!;
            userSession.Accesses!.AddRange(json.ToList());

            ViewData["SessionData"] = userSession;
            ViewData["ActiveRoleId"] = userSession.ActiveRoleId;
            ViewData["ActiveRoleName"] = userSession.ActiveRoleName;
            ViewData["Email"] = userSession.Users.Email;
            ViewData["FullName"] = userSession.Users.FullName;
            ViewData["Department"] = userSession.Users.Department;
            ViewData["NIK"] = userSession.Users.EmployeeId;

            return View();
        }

        [HttpGet("MinePermit/Create/{id}")]
        public IActionResult Create(int id)
        {
            try
            {
                // mengambil session
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Company/contractor/gets/{session!.Users!.CompanyId}", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<List<UserAccess>>(result.ToString()!)!;
                session.Accesses!.AddRange(json.ToList());

                var request2 = new RestRequest($"/api/MinePermit/{id}", method: Method.Get);
                request2.AddHeader("Authorization", "Bearer " + token);
                var result2 = client.Execute<object>(request2);
                var json2 = JsonConvert.DeserializeObject<ResponseData<Permit>>(result2.ToString()!)!;

                ViewData["PermitData"] = json2?.Data;
                ViewData["SessionData"] = session;
                ViewData["ActiveRoleId"] = session.ActiveRoleId;
                ViewData["ActiveRoleName"] = session.ActiveRoleName;
                ViewData["Email"] = session.Users.Email;
                ViewData["FullName"] = session.Users.FullName;
                ViewData["Department"] = session.Users.Department;
                ViewData["NIK"] = session.Users.EmployeeId;
                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return View("Error");
            }
        }

        [HttpGet("MinePermit/GetId/{id}")]
        public IActionResult GetId(int id)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<Permit>>(result.ToString()!)!;

            if (json != null && json.Data != null)
            {
                return Json(new { success = true, permitData = json.Data });
            }
            else
            {
                return Json(new { success = false, message = "Data not found" });
            }
        }

        [HttpGet("MinePermit/Gets/Page")]
        public IActionResult Gets(PagingData pagingData)
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/MinePermit/gets/page", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddQueryParameter("pageNumber", pagingData.PageNumber);
                request.AddQueryParameter("pageSize", pagingData.PageSize);
                request.AddQueryParameter("draw", pagingData.Draw);
                request.AddQueryParameter("search", pagingData.Search);
                request.AddQueryParameter("reqStatus", pagingData.ReqStatus);
                request.AddQueryParameter("department", session!.Users!.Department);
                request.AddQueryParameter("RoleId", session.ActiveRoleId.ToString());
                request.AddQueryParameter("CompanyId", session.Users.CompanyId.ToString());
                request.AddQueryParameter("CreatedCompanyId", session.ActiveCompanyId.ToString());
                request.AddQueryParameter("CreatedDepartmentId", session.ActiveDepartmentId.ToString());

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<PermitDto>>>>(result.ToString()!);
                return Ok(json!.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("MinePermit/Gets/Ktp/{ktp}")]
        public IActionResult GetsByKtp(string ktp)
        {
            try
            {
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/MinePermit/gets/ktp/{ktp}", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<List<Permit>>>(result.ToString()!)!;
                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("MinePermit/Documents/{id}")]
        public IActionResult GetsDocument(int id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/Documents/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<PermitDoc>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpGet("MinePermit/Employee/Find/{search}")]
        public IActionResult GetsEmployeeByName(string search)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;
            ParameterSearch parameterSearch = new ParameterSearch();
            parameterSearch.StringFind = search;
            parameterSearch.DepartmentName = session!.Users!.Department;
            parameterSearch.CompanyId = session.Users.CompanyId;
            parameterSearch.CompanyName = session.Users.CompanyName;

            var client = new RestClientHelper(baseUrl);
            //var request = new RestRequest($"/api/Employee/gets/find/{search}", method: Method.Get);
            var request = new RestRequest($"/api/Employee/gets/find", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(parameterSearch);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<EmployeeDto>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost("MinePermit/Employee/Find")]
        public IActionResult FindEmployeeByName([FromBody] ParameterSearch search)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;
            ParameterSearch parameterSearch = new ParameterSearch();
            parameterSearch.StringFind = search.StringFind;
            parameterSearch.CompanyId = search.CompanyId;
            parameterSearch.CompanyName = search.CompanyName;
            parameterSearch.DepartmentId = session!.ActiveDepartmentId;
            parameterSearch.DepartmentName = session.Users!.Department;

            var client = new RestClientHelper(baseUrl);
            //var request = new RestRequest($"/api/Employee/gets/find/{search}", method: Method.Get);
            var request = new RestRequest($"/api/Employee/gets/find", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(parameterSearch);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<EmployeeDto>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpGet("MinePermit/Employee/Gets/Id/{search}")]
        public IActionResult GetsEmployeeByNik(string search)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Employee/gets/{search}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<EmployeeDto>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost]
        public IActionResult Save([FromBody] Permit permit)
        {
            try
            {
                string endPoint = $"/api/MinePermit";
                Method method = Method.Post;
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                if (permit != null)
                {
                    // Mengambil objek user dari session
                    // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                    var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                    List<int> listRoleId = new List<int>();
                    session!.Roles!.ForEach(role =>
                    {
                        listRoleId.Add(role.Id);
                    });
                    permit.Status = "DRAFT";
                    permit.Tanggal = DateTime.Now;
                    //permit.listRoleId = listRoleId;
                    permit.CreatedBy = session.Users!.EmployeeId;
                    permit.CreatedCompanyId = session.Users.CompanyId; // bisa jg session.ActiveCompanyId jika ingin customize
                    permit.CreatedDepartmentId = session.Users.DepartmentId; // bisa jg session.ActiveDepartmentId jika ingin customize

                    if (permit.Id > 0)
                    {
                        endPoint = $"/api/MinePermit/{permit.Id}";
                        method = Method.Put;
                        permit.UpdatedBy = session.Users.EmployeeId;
                        permit.CreatedCompanyId = session.Users.CompanyId;
                        permit.CreatedDepartmentId = session.Users.DepartmentId;
                    }
                } else
                {
                    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Parameter Is Empty", IsError = true });
                }

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest(endPoint, method: method);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(permit);

                var result = client.Execute<object>(request);
                var response = new ResponseData<Permit>
                {
                    Data = JsonConvert.DeserializeObject<Permit>(result.ToString()!)!,
                    Message = "success",
                    Status = StatusCodes.Status200OK,
                    IsError = false
                };
                //var json = JsonConvert.DeserializeObject<ResponseData<Permit>>(result.ToString());
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public IActionResult Upload([FromForm] ParameterData parameterData)
        {
            ResponseData<PermitDoc> response = new ResponseData<PermitDoc>();
            try
            {
                PermitDoc data = JsonConvert.DeserializeObject<PermitDoc>(parameterData.Data)!;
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

                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                data.CreatedBy = session!.Users!.EmployeeId;
                parameterData.Data = JsonConvert.SerializeObject(data);

                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Attachment/Upload", method: Method.Post);

                // Menambahkan header Authorization
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddHeader("Content-Type", "multipart/form-data");
                // Menambahkan data JSON (permit) ke request body jika ingin mengirim bentuk json
                // request.AddParameter("data", data, ParameterType.GetOrPost);
                // Jika paramater di service api bentuk string maka tak perlu convert
                request.AddParameter("data", parameterData.Data, ParameterType.GetOrPost);
                // Menambahkan file ke request
                var fileBytes = ConvertToByteArray(file);
                request.AddFile("file", fileBytes, file.FileName, file.ContentType);
                request.AddParameter("module", parameterData.Module, ParameterType.GetOrPost);

                // Kirim request
                var result = client.Execute<object>(request);
                response = JsonConvert.DeserializeObject<ResponseData<PermitDoc>>(result.ToString()!)!;
                if (response!.Status == StatusCodes.Status200OK)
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

        // Fungsi untuk mengonversi file ke byte array dengan penanganan error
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

        [HttpGet("MinePermit/File/ById/{id}")]
        public async Task<IActionResult> DisplayFile(int id)
        {
            try
            {
                // Ambil base URL dari konfigurasi
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                RestClient client = new RestClient(baseUrl!);

                // Membuat permintaan ke API untuk mendapatkan file
                var request = new RestRequest($"/api/Attachment/file/byid/{id}", Method.Get);
                var result = await client.ExecuteAsync(request);
                if (result.IsSuccessful)
                {
                    // Deserialisasi hasil API response
                    var response = JsonConvert.DeserializeObject<ResponseData<PermitDoc>>(result.Content!)!;

                    // Periksa jika status respons 200 OK dan file ada
                    if (response!.Status == StatusCodes.Status200OK && response.File != null)
                    {
                        var filename = response.Data!.Filename; // Dapatkan filename dari respons API
                        var fileBytes = response.File; // Ambil file dalam bentuk byte array (langsung biner)

                        var fileExtension = Path.GetExtension(filename)!.ToLowerInvariant();
                        string contentType = fileExtension switch
                        {
                            ".jpg" or ".jpeg" => "image/jpeg",
                            ".png" => "image/png",
                            ".pdf" => "application/pdf",
                            _ => "application/octet-stream"
                        };

                        // Menyediakan file sebagai respons
                        return File(fileBytes, contentType, filename); // Kembalikan file untuk ditampilkan atau didownload
                    }
                    else
                    {
                        return NotFound("File not found.");
                    }
                }
                else
                {
                    return NotFound("File not found.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("MinePermit/File/ByFilename/{filename}")]
        public async Task<IActionResult> GetFile(string filename)
        {
            try
            {
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                RestClient client = new RestClient(baseUrl!);
                var request = new RestRequest($"/api/Attachment/file/byfilename/{filename}", method: Method.Get);
                //var result = await client.ExecuteAsync(request);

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

        [HttpGet("MinePermit/OneDb/ByFilename/{filename}")]
        public async Task<IActionResult> GetFileOneDb(string filename)
        {
            try
            {
                filename = filename.Replace("~", "/");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;

                string baseUrl = configuration.GetSection("baseUrl").Value!;
                RestClient client = new RestClient(baseUrl!);
                var request = new RestRequest($"/api/Ftp/download", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddParameter("path", filename);
                request.AddQueryParameter("path", filename);

                // Melakukan request ke API untuk mendapatkan file
                var response = await client.ExecuteAsync(request);

                // Memastikan bahwa response berhasil
                if (response.IsSuccessful && response.RawBytes != null)
                {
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
                return StatusCode(500, new { message = "An error occurred while processing the file.", error = ex.Message });
            }
        }

        [HttpPost("MinePermit/scan")]
        public IActionResult GetScan([FromBody] ParameterScan param )
        {
            try
            {
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0";
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/MinePermit/scan", method: Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(param);

                var result = client.Execute<object>(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpGet("MinePermit/scan/sign/")]
        public IActionResult GetScanScign(string code)
        {
            // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/scan/sign/{code}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseScanDto<Permit, RequestApproval, Simper>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpGet("MinePermit/Level/ByCompany/{id}")]
        public IActionResult GetLevel(int id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Employee/level/bycompany/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<Levels>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost("MinePermit/Check")]
        public IActionResult Check([FromBody] PermitDto param) {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/check", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(param);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<EmployeeDto>>>(result.ToString()!)!;
            return Ok(json);
        }

        [HttpPost("MinePermit/Delete/Hard/{id}")]
        public IActionResult Delete(int id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/delete/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            return Ok(result);
        }

        public IActionResult CreateOther()
        {
            //var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            // Ambil cookies
            var userSession = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            ViewData["SessionData"] = userSession;
            ViewData["ActiveRoleId"] = userSession!.ActiveRoleId; //session.ActiveRoleId;
            ViewData["ActiveRoleName"] = userSession!.ActiveRoleName;
            ViewData["Email"] = userSession!.Users!.Email;
            ViewData["FullName"] = userSession.Users.FullName;
            ViewData["Department"] = userSession.Users.Department;
            ViewData["NIK"] = userSession.Users.EmployeeId;
            return View();
        }

        [HttpGet("MinePermit/CreateOther/{id}")]
        public IActionResult CreateOther(int id)
        {
            try
            {
                // mengambil session
                // var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Company/contractor/gets/{session!.Users!.CompanyId}", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<List<UserAccess>>(result.ToString()!)!;
                session.Accesses!.AddRange(json.ToList());

                var request2 = new RestRequest($"/api/MinePermit/{id}", method: Method.Get);
                request2.AddHeader("Authorization", "Bearer " + token);
                var result2 = client.Execute<object>(request2);
                var json2 = JsonConvert.DeserializeObject<ResponseData<Permit>>(result2.ToString()!)!;

                ViewData["PermitData"] = json2?.Data;
                ViewData["SessionData"] = session;
                ViewData["ActiveRoleId"] = session.ActiveRoleId;
                ViewData["ActiveRoleName"] = session.ActiveRoleName;
                ViewData["Email"] = session.Users.Email;
                ViewData["FullName"] = session.Users.FullName;
                ViewData["Department"] = session.Users.Department;
                ViewData["NIK"] = session.Users.EmployeeId;
                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return View("Error");
            }
        }

        [HttpPost("MinePermit/Cancel")]
        public IActionResult Cancel([FromBody] PermitDto param)
        {
            var session = CookieHelper.GetObject<UserSession>(Request, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;
            param.CreatedBy = session!.Users!.EmployeeId;
            param.CreatedName = session.Users.FullName;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/MinePermit/cancel", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddJsonBody(param);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<Permit>>(result.ToString()!)!;
            return Ok(json);
        }
    }
}
