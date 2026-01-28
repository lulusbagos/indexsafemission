using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;
using System.Configuration;

namespace MyMine.Controllers
{
    public class SpecialPermitController : Controller
    {
        private IConfiguration configuration;
        public SpecialPermitController(IConfiguration configuration)
        {
            this.configuration = configuration;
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

        [HttpGet("SpecialPermit/gets/page")]
        public IActionResult Gets(PagingData pagingData)
        {
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value;

            var client = new RestClientHelper(baseUrl);
            var request = new RestRequest($"/api/SpecialPermit/gets/page", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddQueryParameter("pageNumber", pagingData.PageNumber);
            request.AddQueryParameter("pageSize", pagingData.PageSize);
            request.AddQueryParameter("draw", pagingData.Draw);
            request.AddQueryParameter("search", pagingData.Search);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<ResponsePaging<List<SpecialPermit>>>>(result.ToString());
            return Ok(json.Data);
        }

        [HttpGet("SpecialPermit/JenisKegiatan/All")]
        public IActionResult GetListStatus()
        {
            List<object> modules = new List<object>();
            modules = JenisKegiatan.GetList();
            return Ok(modules);
        }

        public IActionResult Create()
        {
            var model = new SpecialPermit();
            var listQuestions = new List<string>
                {
                    "Area kerja telah diperiksa, diamankan, dibersihkan, didemarkasi dan diventilasi?",
                    "Peralatan yang akan dipakai termasuk alat komunikasi sudah diperiksa dan memadai?",
                    "Perlu dilakukan uji gas sebelum pekerjaan dimulai?",
                    "Uji gas di daerah itu sudah dilakukan?",
                    "Hasil pengukuran gas berada pada batas yang aman (Combustible < 5 LEL, Oksigen 19.5% - 23.5%, H2S < 10 ppm, CO < 30 ppm)?",
                    "Pengukuran gas dilakukan kembali selama proses kerja berlangsung?",
                    "Peralatan pernafasan diberikan dan dalam keadaan baik serta digunakan?"
                };

            var uid = Guid.NewGuid().ToString();
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            ViewData["SessionData"] = session;
            ViewData["ModelData"] = model;
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            ViewData["ID"] = uid;
            ViewData["IS_NEW"] = "true";
            ViewBag.listActions = JenisKegiatan.GetList();
            ViewBag.listQuestions = listQuestions;
            return View();
        }

        [HttpGet("SpecialPermit/Create/{id}")]
        public IActionResult Create(string id)
        {
            var model = new SpecialPermit();
            var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
            string token = HttpContext.Session.GetString("Token") ?? "0"; ;
            string baseUrl = configuration.GetSection("baseUrl").Value!;

            var client = new RestClientHelper(baseUrl!);
            var request = new RestRequest($"/api/SpecialPermit/form/get/{id}", method: Method.Get);
            request.AddHeader("Authorization", "Bearer " + token);

            var result = client.Execute<object>(request);
            var json = JsonConvert.DeserializeObject<ResponseData<SpecialPermitMapper>>(result.ToString()!)!;
            model = json.Data!.SpecialPermit;
            ViewData["SessionData"] = session;
            ViewData["ModelData"] = model;
            ViewData["ActiveRoleId"] = session.ActiveRoleId;
            ViewData["ActiveRoleName"] = session.ActiveRoleName;
            ViewData["Email"] = session.Users.Email;
            ViewData["FullName"] = session.Users.FullName;
            ViewData["Department"] = session.Users.Department;
            ViewData["NIK"] = session.Users.EmployeeId;
            ViewData["ID"] = id;
            ViewData["IS_NEW"] = "false";
            ViewBag.listActions = JenisKegiatan.GetList();
            ViewBag.listAnswers = json.Data.Answers;
            ViewBag.listDocs = json.Data.SpecialPermitDocs;
            return View();
        }

        [HttpGet("SpecialPermit/Question/Gets")]
        public IActionResult GetsByReqId(PagingData pagingData)
        {
            try
            {
                string token = HttpContext.Session.GetString("Token") ?? "0"; ;
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/SpecialPermit/question/gets", method: Method.Get);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddQueryParameter("search", pagingData.Search);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<List<RequirementsJobQuetion>>(result.ToString()!);
                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Save([FromBody] SpecialPermitMapper param)
        {
            try
            {
                var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                param.SpecialPermit!.EmployeeId = session.Users.EmployeeId;
                if (param == null)
                    return BadRequest("Param null");

                string endpoint = "SpecialPermit/save";
                /*if (param.SpecialPermit!.IsNew != true)
                    endpoint = "SpecialPermit/update";*/

                string token = HttpContext.Session.GetString("Token") ?? "0";
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                var client = new RestClientHelper(baseUrl!);
                var request = new RestRequest($"/api/{endpoint}", method: Method.Post);
                request.AddHeader("Authorization", "Bearer " + token);
                request.AddJsonBody(param);

                var result = client.Execute<object>(request);
                var json = JsonConvert.DeserializeObject<ResponseData<SpecialPermitMapper>>(result.ToString()!);
                //var json = JsonConvert.DeserializeObject<SpecialPermit>(result.ToString()!);
                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }

        [HttpPost]
        public IActionResult Upload([FromForm] ParameterData parameterData)
        {
            ResponseData<SpecialPermitDoc> response = new ResponseData<SpecialPermitDoc>();
            try
            {
                SpecialPermitDoc data = JsonConvert.DeserializeObject<SpecialPermitDoc>(parameterData.Data)!;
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

                var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                data.CreatedBy = session.Users.EmployeeId;
                // ✅ Serialize kembali objek `data` ke string JSON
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
                response = JsonConvert.DeserializeObject<ResponseData<SpecialPermitDoc>>(result.ToString()!)!;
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
                throw;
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
    }
}
