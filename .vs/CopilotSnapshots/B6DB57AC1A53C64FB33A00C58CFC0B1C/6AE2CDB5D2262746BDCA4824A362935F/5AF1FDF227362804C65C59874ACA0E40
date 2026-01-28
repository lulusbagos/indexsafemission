using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Common;
using RestSharp;
using System;
using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyMine.Controllers
{
	public class SimperController : Controller
	{
		IConfiguration configuration;

		public SimperController(IConfiguration configuration)
		{
			this.configuration = configuration;
		}

		private UserSession PopulateSessionViewData()
		{
			var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
			if (session == null)
			{
				throw new InvalidOperationException("User session tidak ditemukan. Silakan login kembali.");
			}

			ViewData["SessionData"] = session;
			ViewData["ActiveRoleId"] = session.ActiveRoleId;
			ViewData["ActiveRoleName"] = session.ActiveRoleName;
			ViewData["Email"] = session.Users.Email;
			ViewData["FullName"] = session.Users.FullName;
			ViewData["Department"] = session.Users.Department;
			ViewData["NIK"] = session.Users.EmployeeId;

			return session;
		}

		public IActionResult Index()
		{
			PopulateSessionViewData();
			return View();
		}

		public IActionResult Create()
		{
			PopulateSessionViewData();
			return View();
		}

        public IActionResult Approval()
        {
            PopulateSessionViewData();
            return View();
        }

        public IActionResult History()
        {
            PopulateSessionViewData();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult PersonalData()
        {
            PopulateSessionViewData();
            return View();
		}

		[HttpGet("session-info")]
		public IActionResult GetSessionInfo()
		{
			var sessionData = HttpContext.Session.GetString("UserSession");
			return Ok(new { SessionContent = sessionData });
		}

		[HttpGet("Simper/Get/Nik/{nik}")]
		public IActionResult Gets(string nik)
		{
			string token = HttpContext.Session.GetString("Token") ?? "0";
			if (string.IsNullOrEmpty(token) || token == "0")
			{
				return Unauthorized("Token tidak valid atau tidak tersedia");
			}
			string baseUrl = configuration.GetSection("baseUrl").Value;

			var client = new RestClientHelper(baseUrl);
			var request = new RestRequest($"/api/MinePermit/get/nik/{nik}", method: Method.Get);
			request.AddHeader("Authorization", "Bearer " + token);

			var result = client.Execute<object>(request);
			var json = JsonConvert.DeserializeObject<ResponseData<Permit>>(result.ToString());
			return Ok(json);
		}

		[HttpGet("Simper/GetAll")]
		public IActionResult GetAll()
		{
			var session = PopulateSessionViewData();
			string token = HttpContext.Session.GetString("Token") ?? "0";
			string baseUrl = configuration.GetSection("baseUrl").Value;

			var client = new RestClientHelper(baseUrl);
			var request = new RestRequest("/api/Simper/simper-karyawan", Method.Get);
			request.AddHeader("Authorization", "Bearer " + token);
			request.AddQueryParameter("department", session.Users.Department);

			var result = client.Execute<object>(request);
			var json = JsonConvert.DeserializeObject<ResponseData<List<SimperJoin>>>(result.ToString());
			return Ok(json);
		}

		[HttpGet("Simper/FetchPengajuan")]
		public IActionResult FetchPengajuan([FromQuery] PagingData pagingData)
		{
			try
			{
				var session = PopulateSessionViewData(); // ensure session is valid
				string token = HttpContext.Session.GetString("Token") ?? "0";
				if (string.IsNullOrEmpty(token) || token == "0")
				{
					return Unauthorized("Token tidak valid atau tidak tersedia.");
				}

				string baseUrl = configuration.GetSection("baseUrl").Value ?? string.Empty;
				var client = new RestClient(baseUrl);
				
				// Use the new my-submissions endpoint instead
				var request = new RestRequest("/api/Simper/my-submissions", Method.Get);
				request.AddHeader("Authorization", "Bearer " + token);

				var sessionPayload = JsonConvert.SerializeObject(session);
				request.AddQueryParameter("session", sessionPayload);

				var result = client.Execute(request);
				
				Console.WriteLine($"[FetchPengajuan] API Response Status: {result.StatusCode}");
				Console.WriteLine($"[FetchPengajuan] API Response Content: {result.Content}");
				
				return new ContentResult
				{
					StatusCode = (int)result.StatusCode,
					Content = result.Content ?? string.Empty,
					ContentType = result.ContentType ?? "application/json"
				};
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[FetchPengajuan] Error: {ex.Message}");
				return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Gagal memuat data pengajuan.", detail = ex.Message });
			}
		}
		[HttpGet("Simper/FindEmployees")]
		public IActionResult FindEmployees(string? q)
		{
			try
			{
				string token = HttpContext.Session.GetString("Token") ?? "0";
				string baseUrl = configuration.GetSection("baseUrl").Value ?? string.Empty;

				if (string.IsNullOrEmpty(token) || token == "0")
				{
					return Unauthorized(new {
						status = 401,
						message = "Token tidak valid atau tidak tersedia.",
						data = new List<object>()
					});
				}

				var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
				if (session == null)
				{
					return Unauthorized(new {
						status = 401,
						message = "Session tidak ditemukan. Silakan login ulang.",
						data = new List<object>()
					});
				}

				var client = new RestClient(baseUrl);
				var request = new RestRequest("/api/ReportApproval/employees", Method.Get);
				request.AddHeader("Authorization", "Bearer " + token);

				if (!string.IsNullOrWhiteSpace(q))
				{
					request.AddQueryParameter("q", q);
				}

				if (session.ActiveCompanyId.HasValue)
				{
					request.AddQueryParameter("createdCompanyId", session.ActiveCompanyId.Value);
				}

				if (session.ActiveDepartmentId.HasValue)
				{
					request.AddQueryParameter("createdDepartmentId", session.ActiveDepartmentId.Value);
				}

				var response = client.Execute(request);

				if (!response.IsSuccessful)
				{
					var statusCode = (int)(response.StatusCode == 0 ? HttpStatusCode.InternalServerError : response.StatusCode);
					return StatusCode(statusCode, new ResponseData<List<PermitEmployeeDto>>
					{
						Status = statusCode,
						Message = response.ErrorMessage ?? "Gagal memuat data karyawan.",
						Data = new List<PermitEmployeeDto>()
					});
				}

				var payload = string.IsNullOrWhiteSpace(response.Content) ? "" : response.Content;
				var json = JsonConvert.DeserializeObject<ResponseData<List<PermitEmployeeDto>>>(payload);

				if (json == null)
				{
					return Ok(new ResponseData<List<PermitEmployeeDto>>
					{
						Status = StatusCodes.Status200OK,
						Message = "Tidak ada data ditemukan",
						Data = new List<PermitEmployeeDto>()
					});
				}

				return Ok(json);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[FindEmployees] Error: {ex.Message}");
				return Ok(new ResponseData<List<PermitEmployeeDto>>
				{
					Status = StatusCodes.Status500InternalServerError,
					Message = ex.Message,
					Data = new List<PermitEmployeeDto>()
				});
			}
		}

		[HttpGet("Simper/GetSimper")]
		public IActionResult GetSimper(string id)
		{
			string token = HttpContext.Session.GetString("Token") ?? "0";
			string baseUrl = configuration.GetSection("baseUrl").Value;

			if (string.IsNullOrEmpty(token) || token == "0")
			{
				return Unauthorized("Invalid or missing token.");
			}

			var client = new RestClient(baseUrl);
			var request = new RestRequest("/api/Simper/{id}", Method.Get);
			request.AddUrlSegment("id", id);
			request.AddHeader("Authorization", "Bearer " + token);

			RestResponse result = client.Execute(request);

			if (result.StatusCode == HttpStatusCode.OK)
			{
				var json = JsonConvert.DeserializeObject<ResponseData<List<SimperJoin>>>(result.Content);
				return Ok(json);
			}
			else
			{
				return StatusCode((int)result.StatusCode, result.Content);
			}
		}

		[HttpGet("Simper/GetSimperUnit/{id}")]

		public IActionResult GetSimperUnit(string id)
		{
			try
			{
				string token = HttpContext.Session.GetString("Token") ?? "0";
				string baseUrl = configuration.GetSection("baseUrl").Value;

				if (string.IsNullOrEmpty(token) || token == "0")
				{
					return Unauthorized("Invalid or missing token.");
				}

				var client = new RestClient(baseUrl);
				var request = new RestRequest("/api/Simper/simper-unit/{id}", Method.Get);
				request.AddUrlSegment("id", id);
				request.AddHeader("Authorization", "Bearer " + token);

				RestResponse result = client.Execute(request);

				if (result.StatusCode == HttpStatusCode.OK)
				{
					var json = JsonConvert.DeserializeObject<ResponseData<List<SimperUnitJoin>>>(result.Content);
					return Ok(json);
				}
				else
				{
					return StatusCode((int)result.StatusCode, result.Content);
				}
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
				//throw;
			}

		}

		[HttpGet("Simper/Doc/{simperId}/{documentName}")]
		public async Task<IActionResult> Doc(string simperId, string documentName)
		{
			try
			{
				// Ambil base URL API dari konfigurasi (mengikuti casing appsettings)
				string baseUrl = configuration.GetSection("baseUrl").Value;

				if (string.IsNullOrEmpty(baseUrl))
				{
					return StatusCode(500, "Base URL is not configured.");
				}

				// Buat RestClient dengan base URL API
				RestClient client = new RestClient(baseUrl);

				// Buat request ke API lain dengan SimperId & DocumentName
				var request = new RestRequest($"/api/Simper/file/bySimper/{simperId}/{documentName}", Method.Get);

				// Eksekusi permintaan ke API lain
				var response = await client.ExecuteAsync(request);

				// Periksa apakah file ditemukan
				if (response.IsSuccessful && response.RawBytes != null)
				{
					// Tentukan content type berdasarkan ekstensi file


					// Kembalikan file sebagai response
					return File(response.RawBytes, response.ContentType);
				}

				return NotFound("File not found or failed to retrieve file from API.");
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "An error occurred while processing the file.", error = ex.Message });
			}
		}


		[HttpPost]
		public IActionResult Insert([FromBody] PersonalData simper)
		{
			try
			{
				if (simper == null)
				{
					return BadRequest("Data tidak boleh kosong.");
				}

				string token = HttpContext.Session.GetString("Token") ?? "0";
				string baseUrl = configuration.GetSection("baseUrl").Value;
				var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
				if (session == null)
				{
					return Unauthorized("Session tidak ditemukan.");
				}

				var dto = new SimperCreateDto
				{
					Id = simper.Id > 0 ? simper.Id : null,  // ✅ NEW: For update
					PermitId = simper.PermitId ?? 0,
					Nomor = simper.Nomor ?? string.Empty,
					NomorSim = simper.NomorSim,  // ✅ NEW
					Tanggal = simper.Tanggal ?? DateTime.UtcNow,
					Status = simper.Status ?? StatusApproval.WAITING,
					Kacamata = simper.kacamata ?? false,
					MasaBerlaku = simper.MasaBerlaku,  // Masa berlaku SIM
					MasaBerlakuSio = simper.MasaBerlakuSio,  // ✅ NEW
					JenisSimper = simper.jenis_simper ?? string.Empty,
					Units = new List<SimperUnitDto>
					{
						new SimperUnitDto
						{
							Kendaraan = simper.Kendaraan ?? string.Empty,
							JenisSimper = simper.jenis_simper ?? string.Empty,
							JamMin = simper.JamMin ?? 0,
							JamAktual = simper.JamAktual ?? 0,
							Akses = simper.Akses ?? string.Empty
						}
					},
					Documents = new List<SimperDocDto>(),
					Session = JsonConvert.SerializeObject(session)
				};

				var client = new RestClient(baseUrl);
				var request = new RestRequest("/api/Simper", Method.Post);
				request.AddHeader("Authorization", "Bearer " + token);
				request.AddHeader("Content-Type", "application/json");
				request.AddJsonBody(dto);

				var restResult = client.Execute(request);

				if (!restResult.IsSuccessful)
				{
					return StatusCode((int)restResult.StatusCode, restResult.Content);
				}

				dynamic parsed = JsonConvert.DeserializeObject(restResult.Content ?? string.Empty)!;
				string? createdId = parsed?.Data;
				string? reqId = parsed?.ReqId;
				string status = simper.Status ?? StatusApproval.WAITING;

				var response = new
				{
					success = true,
					message = "Data berhasil disimpan",
					data = new
					{
						status,
						id = createdId,
						permitId = simper.PermitId,
						reqId
					}
				};

				return Ok(response);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		public async Task<IActionResult> Upload([FromForm] ParameterData parameterData)
		{
			try
			{
				var simperDoc = JsonConvert.DeserializeObject<SimperDoc>(parameterData.Data ?? string.Empty);
				if (simperDoc == null)
				{
					return BadRequest("Invalid data format.");
				}

                var session = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserSession");
                var createdBy = session?.Users?.EmployeeId;
                if (!string.IsNullOrWhiteSpace(createdBy))
                {
                    simperDoc.CreatedBy = createdBy;
                    parameterData.Data = JsonConvert.SerializeObject(simperDoc);
                }
				
				if (simperDoc.SimperId <= 0)
				{
					return BadRequest("SimperId tidak valid.");
				}


				var file = parameterData.File;
				if (file == null || file.Length == 0)
				{
					return BadRequest("No file uploaded.");
				}

				string token = HttpContext.Session.GetString("Token") ?? "0";
				if (string.IsNullOrEmpty(token) || token == "0")
				{
					return Unauthorized("Invalid or missing token.");
				}

				string baseUrl = configuration.GetSection("baseUrl").Value;
				var client = new RestClient(baseUrl);
				var request = new RestRequest("/api/Attachment/uploadsimper", Method.Post)
				{
					AlwaysMultipartFormData = true
				};
				request.AddHeader("Authorization", "Bearer " + token);
				request.AddParameter("data", parameterData.Data);
				var module = string.IsNullOrWhiteSpace(parameterData.Module) ? "SIMPER" : parameterData.Module;
				request.AddParameter("module", module);
				request.AddParameter("SimperId", simperDoc.SimperId);
				var fileBytes = ConvertToByteArray(file);
				request.AddFile("file", fileBytes, file.FileName, file.ContentType ?? "application/octet-stream");

				var response = await client.ExecuteAsync(request);
				if (!response.IsSuccessful)
				{
					var statusCode = response.StatusCode == 0 ? HttpStatusCode.BadRequest : response.StatusCode;
					var message = response.Content ?? response.ErrorMessage ?? "Gagal mengunggah dokumen SIMPER.";
					return StatusCode((int)statusCode, new { Status = (int)statusCode, Message = message });
				}

				var payload = string.IsNullOrWhiteSpace(response.Content)
					? null
					: JsonConvert.DeserializeObject<ResponseData<SimperDoc>>(response.Content);

				if (payload == null)
				{
					return Ok(new ResponseData<object>
					{
						Status = StatusCodes.Status200OK,
						Message = "File uploaded successfully.",
						Data = null
					});
				}

				return Ok(payload);
			}
			catch (Exception ex)
			{
				return BadRequest(new ResponseData<object>
				{
					Status = StatusCodes.Status400BadRequest,
					Message = $"{ex.Message}, {ex.InnerException?.Message}"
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

		[HttpDelete("Simper/DeleteSimper/{id}")]
		public IActionResult DeleteSimper(string id)
		{
			try
			{
				string token = HttpContext.Session.GetString("Token") ?? "0";
				string baseUrl = configuration.GetSection("baseUrl").Value;

				if (string.IsNullOrEmpty(token) || token == "0")
				{
					return Unauthorized("Invalid or missing token.");
				}

				var client = new RestClient(baseUrl);

				// Hapus dari /api/Simper/simper/{id}
				var requestSimper = new RestRequest($"/api/Simper/simper/{id}", Method.Delete);
				requestSimper.AddHeader("Authorization", "Bearer " + token);
				RestResponse responseSimper = client.Execute(requestSimper);

				if (responseSimper.StatusCode != HttpStatusCode.OK && responseSimper.StatusCode != HttpStatusCode.NoContent)
				{
					return StatusCode((int)responseSimper.StatusCode, responseSimper.Content);
				}

				// Hapus dari /api/Simper/simper-unit/{simperId}
				var requestSimperUnit = new RestRequest($"/api/Simper/simper-unit/{id}", Method.Delete);
				requestSimperUnit.AddHeader("Authorization", "Bearer " + token);
				RestResponse responseSimperUnit = client.Execute(requestSimperUnit);

				if (responseSimperUnit.StatusCode != HttpStatusCode.OK && responseSimperUnit.StatusCode != HttpStatusCode.NoContent)
				{
					return StatusCode((int)responseSimperUnit.StatusCode, responseSimperUnit.Content);
				}

				return Ok(new { success = true, message = "Data berhasil dihapus." }); // Perbaikan di sini
			}
			catch (Exception ex)
			{
				return BadRequest(new { success = false, message = ex.Message });
			}
		}

		[HttpGet("Simper/Documents/{simperId}")]
		public IActionResult GetSimperDocuments(long simperId)
		{
			if (simperId <= 0)
			{
				return BadRequest(new { status = StatusCodes.Status400BadRequest, message = "SimperId tidak valid." });
			}

			string token = HttpContext.Session.GetString("Token") ?? "0";
			if (string.IsNullOrEmpty(token) || token == "0")
			{
				return Unauthorized("Invalid or missing token.");
			}

			string baseUrl = configuration.GetSection("baseUrl").Value;
			var client = new RestClient(baseUrl);
			var request = new RestRequest("/api/Simper/documents/{simperId}", Method.Get);
			request.AddUrlSegment("simperId", simperId);
			request.AddHeader("Authorization", "Bearer " + token);

			var response = client.Execute(request);
			if (!response.IsSuccessful)
			{
				var statusCode = (int)(response.StatusCode == 0 ? HttpStatusCode.InternalServerError : response.StatusCode);
				return StatusCode(statusCode, response.Content);
			}

			return Content(response.Content ?? string.Empty, response.ContentType ?? "application/json");
		}
	}
}
