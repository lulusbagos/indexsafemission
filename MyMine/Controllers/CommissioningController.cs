using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using DinkToPdf;
using DinkToPdf.Contracts;

namespace MyMine.Controllers
{
    public class CommissioningController : Controller
    {
        private IConfiguration configuration;
        private readonly IConverter _converter;
        private readonly IWebHostEnvironment _env;
        public CommissioningController(IConfiguration configuration, IConverter converter, IWebHostEnvironment env)
        {
            this.configuration = configuration;
            _converter = converter;
            _env = env;
        }

        public IActionResult Index()
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["SessionData"] = session;
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            return View();
        }

        [HttpGet("Commissioning/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/Commissioning/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);
            request.AddQueryParameter("department", session.Users.Department);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<Commissioning>>>>(result.ToString()!);
            return Ok(json!.Data);
        }

        public IActionResult Create()
        {
            var uid = Guid.NewGuid().ToString();
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["SessionData"] = session;
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            ViewData["ID"] = uid;
            return View();
        }

        [HttpGet("Commissioning/GetByEqupment/Number/{find}")]
        public IActionResult GetsByNumber(string find) {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/Commissioning/byequipment/number/{find}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<Commissioning>>>(result!.ToString()!);
            return Ok(json);
        }

        [HttpGet("Commissioning/Create/{id}")]
        public IActionResult Create(string id)
        {
            try
            {
                var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Commissioning/{id}", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<Commissioning>>(result.ToString()!);
                ViewData["CommissioningData"] = json?.Data;
                ViewData["SessionData"] = session;
                ViewData["ActiveRoleId"] = session.ActiveRoleId;
                ViewData["ActiveRoleName"] = session.ActiveRoleName;
                ViewData["Email"] = session.Users.Email;
                ViewData["FullName"] = session.Users.FullName;
                ViewData["Department"] = session.Users.Department;
                ViewData["NIK"] = session.Users.EmployeeId;
                ViewData["ID"] = id;
                return View();
            }
            catch (Exception)
            {
                return View("Error");
            }
        }

        [HttpGet("Commissioning/Category/List")]
        public IActionResult GetsCategory()
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Equipment/category/list", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<string>>>(result.ToString()!);
            return Ok(json);
        }

        [HttpGet("Commissioning/Category/{find}")]
        public IActionResult GetTypeByCategory(string find) {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Equipment/byCategory/{find}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<string>>>(result.ToString()!);
            return Ok(json);
        }

        [HttpGet("Commissioning/Equipment/List/{find}")]
        public IActionResult GetListEquipment(string find)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/Equipment/list/{find}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<Equipment>>>(result.ToString()!);
            return Ok(json);
        }

        [HttpGet("Commissioning/Company/List/{find}")]
        public IActionResult GetListCompany(string find)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/Equipment/company/list/{find}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<string>>>(result.ToString()!);
            return Ok(json);
        }

        [HttpGet("Commissioning/Equipment/Get/{id}")]
        public IActionResult GetEquipment(int id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/Equipment/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<Equipment>>(result.ToString()!);
            return Ok(json);
        }

        public IActionResult Upload([FromForm] ParameterData parameterData)
        {
            ResponseData<CommissioningDoc> response = new ResponseData<CommissioningDoc>();
            try
            {
                CommissioningDoc data = JsonConvert.DeserializeObject<CommissioningDoc>(parameterData.Data)!;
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
                response = JsonConvert.DeserializeObject<ResponseData<CommissioningDoc>>(result.ToString()!)!;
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

        [HttpGet("Commissioning/Documents/{id}")]
        public IActionResult GetsDocument(string id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Commissioning/Documents/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<CommissioningDoc>>>(result.ToString()!);
            return Ok(json);
        }

        [HttpPost]
        public IActionResult Save([FromBody] Commissioning commissioning)
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            commissioning.EquipmentDepartment = session.Users.Department;
            commissioning.CreatedBy = session.Users.EmployeeId;
            commissioning.CreatedName = session.Users.FullName;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Commissioning", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(commissioning);

            var result = client.Execute<object>(request);
            var response = new ResponseData<Commissioning>
            {
                Data = JsonConvert.DeserializeObject<Commissioning>(result.ToString()!)!,
                Message = "success",
                Status = StatusCodes.Status200OK,
                IsError = false
            };
            return Ok(response);
            /*var json = JsonConvert.DeserializeObject<ResponseData<Commissioning>>(result.ToString());
            return Ok(json);*/
        }

        [HttpGet("Commissioning/Inpsector/Get/{id}")]
        public IActionResult GetInspctor(string id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Commissioning/inspector/get/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<List<string>>>(result.ToString()!);
            return Ok(json);
        }

        [HttpPost("Commissioning/Inspector/Save")]
        public ActionResult SaveInspector([FromBody] CommissioningInspector commissioningInspector)
        {
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            commissioningInspector.CreatedBy = session.Users.EmployeeId;
            commissioningInspector.CreatedAt = DateTime.Now;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/Commissioning/inspector/save", method: Method.Post);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(commissioningInspector);

            var result = client.Execute<object>(request);
            var response = new ResponseData<Commissioning>
            {
                Data = JsonConvert.DeserializeObject<Commissioning>(result.ToString()!)!,
                Message = "success",
                Status = StatusCodes.Status200OK,
                IsError = false
            };
            return Ok(response);
            /*var json = JsonConvert.DeserializeObject<ResponseData<Commissioning>>(result.ToString());
            return Ok(json);*/
        }

        public IActionResult GeneratePDF()
        {
            try
            {
                var imagePath = Path.Combine(_env.WebRootPath, "images", "error-img.png");
                //var imagePath = "/images/error-img.png";  // Relatif ke wwwroot
                // Ganti dengan alamat IP lokal + port project kamu
                string baseUrl = "http://127.0.0.1:7291";  // BUKAN localhost
                string imageUrl = $"{baseUrl}/images/logo.png";
                var pdfPath = Path.Combine(_env.WebRootPath, "pdfs", "generated.pdf");

                // Baca gambar dan encode base64
                var imageBytes = System.IO.File.ReadAllBytes(imagePath);
                var base64Image = Convert.ToBase64String(imageBytes);
                var imageDataUrl = $"data:image/png;base64,{base64Image}";

                // Buat folder pdfs jika belum ada
                Directory.CreateDirectory(Path.GetDirectoryName(pdfPath)!);

                // Buat konten HTML
                var htmlContent = $@"
                    <html>
                    <body>
                        <h1>Contoh PDF dari .NET 8</h1>
                        <p>Gambar ini embed sebagai base64:</p>
                        <img src='{imageDataUrl}' width='300' />
                    </body>
                    </html>";

                var doc = new HtmlToPdfDocument()
                {
                    GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Out = pdfPath
                },
                    Objects = {
                    new ObjectSettings() {
                        HtmlContent = htmlContent
                    }
                }
                };

                _converter.Convert(doc);

                return Ok(new { success = true, path = "/pdfs/generated.pdf" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpGet("Commissioning/Get/PDF/{id}")]
        public IActionResult GetPDFx(string id)
        {
            try
            {
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value ?? "";

                var client = new RestClientHelper(baseUrl);
                var request = new RestRequest($"/api/Commissioning/get/pdf/{id}", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);

                var result = client.Execute<object>(request);
                //var json = JsonConvert.DeserializeObject<ResponseData<Commissioning>>(result.ToString());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Commissioning/Submission/PDF/{id}")]
        public async Task<IActionResult> GetPDF(string id)
        {
            try
            {
                string token = HttpContext.Session.GetString("Token") ?? "0";
                string baseUrl = configuration.GetSection("baseUrl").Value ?? "";

                RestClient client = new RestClient(baseUrl!);
                var request = new RestRequest($"/api/Commissioning/submission/pdf/{id}", Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);

                var response = await client.ExecuteAsync(request);

                if (response == null || response.RawBytes == null)
                {
                    return NotFound("File not found or failed to retrieve file from API.");
                }

                // Ambil content type dari header response
                var contentType = response.ContentType ?? "application/octet-stream";

                // Ambil filename dari header Content-Disposition
                var contentDisposition = response.Headers!.FirstOrDefault(h => h.Name == "Content-Disposition")?.Value?.ToString();
                string fileName = "pengajuan-commissioning.pdf"; // default

                if (!string.IsNullOrEmpty(contentDisposition))
                {
                    // Parse filename dari content-disposition
                    var fileNameMatch = System.Text.RegularExpressions.Regex.Match(contentDisposition, @"filename=""(?<filename>[^""]+)""");
                    if (fileNameMatch.Success)
                    {
                        fileName = fileNameMatch.Groups["filename"].Value;
                    }
                }

                return File(response.RawBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing the file.", error = ex.Message });
            }
        }

        [HttpGet("Commissioning/Certificate/{id}")]
        public async Task<IActionResult> GetCertificate(string id)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0";
            string baseUrl = configuration.GetSection("baseUrl").Value ?? "";

            RestClient client = new RestClient(baseUrl!);
            var request = new RestRequest($"/api/Commissioning/cerificate/pdf/{id}", Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var response = await client.ExecuteAsync(request);

            if (response == null || response.RawBytes == null)
            {
                return NotFound("File not found or failed to retrieve file from API.");
            }

            // Ambil content type dari header response
            var contentType = response.ContentType ?? "application/octet-stream";

            // Ambil filename dari header Content-Disposition
            var contentDisposition = response.Headers!.FirstOrDefault(h => h.Name == "Content-Disposition")?.Value?.ToString();
            string fileName = "download.pdf"; // default

            if (!string.IsNullOrEmpty(contentDisposition))
            {
                // Parse filename dari content-disposition
                var fileNameMatch = System.Text.RegularExpressions.Regex.Match(contentDisposition, @"filename=""(?<filename>[^""]+)""");
                if (fileNameMatch.Success)
                {
                    fileName = fileNameMatch.Groups["filename"].Value;
                }
            }

            return File(response.RawBytes, contentType, fileName);
        }
    }
}
