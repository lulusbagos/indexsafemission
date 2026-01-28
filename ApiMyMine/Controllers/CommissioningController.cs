using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Modes;
using System;
using DinkToPdf;
using DinkToPdf.Contracts;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommissioningController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly HanomanDbContext _oneDbcontext;
        private readonly AppDbContext _dbcontext;
        private readonly IConverter _converter;
        private IConfiguration _config;

        public CommissioningController(IWebHostEnvironment env, AppDbContext context, HanomanDbContext oneDbContext, IConfiguration configuration, IConverter converter)
        {
            _env = env;
            _oneDbcontext = oneDbContext;
            _dbcontext = context;
            _config = configuration;
            _converter = converter;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Gets()
        {
            try
            {
                var result = await _dbcontext.Commissionings.ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
            
        }

        [Authorize]
        [HttpGet("byequipment/number/{find}")]
        public async Task<IActionResult> GetsNumber(string find)
        {
            try
            {
                var result = await _dbcontext.Commissionings.Where(o => o.EquipmentNo == find).ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }

        }

        [Authorize]
        [HttpGet("byequipment/plate/{find}")]
        public async Task<IActionResult> GetsPlate(string find)
        {
            try
            {
                var result = await _dbcontext.Commissionings.Where(o => o.EquipmentPlateNo == find).ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }

        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Commissioning>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Commissioning> result = new List<Commissioning>();
            var response = new ResponsePaging<List<Commissioning>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageNumber <= 0)
                {
                    return BadRequest("Nomor halaman dan ukuran halaman harus lebih besar dari 0.");
                }

                var totalData = 0;
                IQueryable<Commissioning> commissioningQuery = _dbcontext.Commissionings;
                IQueryable<RequestApproval> requestQuery = _dbcontext.RequestApprovals;
                IQueryable<Workflow> workflowQuery = _dbcontext.Workflows;
                IQueryable<Roles> roleQuery = _dbcontext.Roles;

                var queryJoin = from c in commissioningQuery
                                join ra in requestQuery on c.ReqId equals ra.ReqId into rq
                                from ra in rq.DefaultIfEmpty()
                                join w in workflowQuery on ra.WorkflowId equals w.Id into wfq
                                from w in wfq.DefaultIfEmpty()
                                join r in roleQuery on w.RoleId equals r.Id into qjR
                                from r in qjR.DefaultIfEmpty()
                                where ra.IsCurrentDocument == true && c.EquipmentDepartment == pagingData.Department
                                orderby c.CreatedAt descending
                                select new Commissioning
                                {
                                    Id = c.Id,
                                    SubmissionType = c.SubmissionType,
                                    SubmitionDate = c.SubmitionDate,
                                    ReqId = ra.ReqId,
                                    Status = c.Status,
                                    CommissioningAccess = c.CommissioningAccess,
                                    IsHeavyEquipment = c.IsHeavyEquipment,
                                    EquipmentCategory = c.EquipmentCategory,
                                    EquipmentNo = c.EquipmentNo,
                                    EquipmentMerk = c.EquipmentMerk,
                                    EquipmentType = c.EquipmentType,
                                    EquipmentPlateNo = c.EquipmentPlateNo,
                                    EquipmentCompanyName = c.EquipmentCompanyName,
                                    EquipmentDepartment = c.EquipmentDepartment,
                                    EquipmentModel = c.EquipmentModel,
                                    WorkflowId = ra.WorkflowId,
                                    WorkflowName = w.WorkflowName,
                                    LevelApproval = ra.LevelApproval,
                                    RoleId = w.RoleId,
                                    RoleName = r.RoleName,
                                    CreatedBy = c.CreatedBy,
                                    CreatedName = c.CreatedName,
                                };

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    queryJoin = queryJoin.Where(c => EF.Functions.Like(c.SubmitionNo!.ToLower(), $"%{pagingData.Search}%")
                                              || EF.Functions.Like(c.EquipmentCompanyName!.ToLower(), $"%{pagingData.Search}%")
                                              || EF.Functions.Like(c.EquipmentCategory!.ToLower(), $"%{pagingData.Search}%")
                                              || EF.Functions.Like(c.EquipmentNo!.ToLower(), $"%{pagingData.Search}%")
                                              || EF.Functions.Like(c.CommissioningAccess!.ToLower(), $"%{pagingData.Search}%"));
                }

                totalData = await queryJoin.CountAsync();
                result = await queryJoin
                            .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                            .Take(pagingData.PageSize)
                            .ToListAsync();
                response = new ResponsePaging<List<Commissioning>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalData,
                    RecordsFiltered = totalData,
                    Data = result,
                    IsError = false
                };
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<Commissioning>>
                {
                    Draw = pagingData.Draw,
                    Message = ex.Message,
                    IsError = true,
                };
            }
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Berhasil", Data = response });
        }


        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _dbcontext.Commissionings.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
        }

        [Authorize]
        [HttpGet("submission/pdf/{id}")]
        public async Task<IActionResult> GetSubmissionPdf(string id)
        {
            string filename = string.Empty;
            string imageLogo = $"data:image/png;base64, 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";
            string imageEquipment = $"data:image/png;base64, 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";
            string elementImage = $"<span>Gambar tidak ditemukan</span>";
            var result = await _dbcontext.Commissionings.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            filename = $"{result.EquipmentNo}-{result.EquipmentDepartment}.pdf";
            var doc = await _dbcontext.CommissioningDocs.Where(o => o.CommissioningId == id && o.DocumentName == "KENDARAAN").OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync();
            if (doc != null && System.IO.File.Exists(doc.FilePath))
            {
                var imageBytes = System.IO.File.ReadAllBytes(doc.FilePath);
                var base64Image = Convert.ToBase64String(imageBytes);
                imageEquipment = $"data:image/png;base64,{base64Image}";
                result!.EquipmentPhotoBase64 = imageEquipment;
                elementImage = $"<img src='{imageEquipment}' width='300' />";
            }
            else
            {
                // Optional: log error atau isi nilai default
                Console.WriteLine("File tidak ditemukan di path: " + doc?.FilePath);
            }

            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value ?? "";
            var filePath = Path.Combine(fileStorageOptions!, "PDF", "COMMISSIONING", filename);
            var directoryPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath!);
            }

            // Buat konten HTML
            var htmlContent = $@"
                    <html>
                    <body>
                        <table width=""100%"" border=""1"" cellpadding=""2"" cellspacing=""0"">
                            <thead>
                                <tr>
                                    <td rowspan=""2""><img src='{imageLogo}' width='128' /></td>
                                    <td>PT INDEXIM COALINDO</td>
                                </tr>
                                <tr>
                                    <td>PENGAJUAN COMMISSIONING</td>
                                </tr>
                            </thead>
                        </table>
                        <br />
                        <table width=""100%"" border=""1"" cellpadding=""5"" cellspacing=""0"">
                          <tr>
                            <th>Jenis Pengajuan: {result.SubmissionType}</th>
                            <th>Area: {result.CommissioningAccess}</th>
                          </tr>
                          <tr>
                            <th>Jenis Pengajuan: {result.SubmitionDate}</th>
                            <th>&nbsp;</th>
                          </tr>
                          <tr>
                            <td>Kategori Alat: {result.EquipmentCategory}</td>
                            <td>Janis Alat: {result.EquipmentType}</td>
                          </tr>
                          <tr>
                            <td>Nomor Alat: {result.EquipmentNo}</td>
                            <td>Nomor Polisi: {result.EquipmentPlateNo}</td>
                          </tr>
                          <tr>
                            <td>Merk: {result.EquipmentMerk}</td>
                            <td>Model: {result.EquipmentModel}</td>
                          </tr>
                          <tr>
                            <td>Rangka: {result.EquipmentChassis}</td>
                            <td>Tahun Pembuatan: {result.EquipmentProductYear}</td>
                          </tr>
                          <tr>
                            <td>Perusahaan: {result.EquipmentCompanyName}</td>
                            <td>Departemen: {result.EquipmentDepartment}</td>
                          </tr>
                          <tr>
                            <td colspan=""2"">
                            <div>Foto Kendaraan:</div>
                            <div>{elementImage}</div>
                            </td>
                          </tr>
                        </table>
                    </body>
                    </html>";

            var dhtmlpdf = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Out = filePath
                },
                Objects = {
                    new ObjectSettings() {
                        HtmlContent = htmlContent
                    }
                }
            };

            _converter.Convert(dhtmlpdf);

            // Baca file
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            // Tentukan content type berdasarkan ekstensi file
            var fileExtension = Path.GetExtension(filename).ToLowerInvariant();
            string contentType = fileExtension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".avif" => "image/avif",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                ".doc" or ".docx" => "application/msword",
                ".txt" => "text/plain",
                _ => "application/octet-stream" // Default untuk file lain yang tidak terdeteksi
            };

            // Kembalikan file dengan content type yang sesuai
            return File(fileBytes, contentType, filename);

            //return Ok(new { success = true, path = filePath });
            //return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
        }

        [Authorize]
        [HttpGet("cerificate/pdf/{id}")]
        public async Task<IActionResult> GetCertificate(string id)
        {
            string imageLogo = $"data:image/png;base64, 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";

            var result = await _dbcontext.Commissionings.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            var detail = await _dbcontext.CommissioningInspectors.Where(o => o.CommissioningId == id && o.PositionTeam == "SAFETY").FirstOrDefaultAsync();

            string filename = $"Sertifikat Commissioning {result.EquipmentNo}.pdf";
            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value ?? "";
            var filePath = Path.Combine(fileStorageOptions!, "COMMISSIONING", "CERTIFICATE", filename);
            var directoryPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath!);
            }

            var templatePath = Path.Combine(_env.ContentRootPath, "Templates", "commissioning-certificate.html");
            var htmlContent = System.IO.File.ReadAllText(templatePath);

            // Path absolut gambar
            var imageFolder = Path.Combine(_env.ContentRootPath, "Assets", "images");
            var imageUri = "file:///" + imageFolder.Replace("\\", "/");
            htmlContent = htmlContent.Replace("__IMAGE_PATH__", imageUri);
            htmlContent = htmlContent
                .Replace("{{Merk}}", result.EquipmentMerk ?? "-")
                .Replace("{{Type}}", result.EquipmentCategory ?? "-")
                .Replace("{{Jenis}}", result.EquipmentType ?? "-")
                .Replace("{{Tahun}}", result.EquipmentProductYear?.ToString() ?? "-")
                .Replace("{{Perusahaan}}", result.EquipmentCompanyName ?? "-")
                .Replace("{{Commissioner}}", detail!.Fullname ?? "-")
                .Replace("{{DateCommissioning}}", detail!.InspectionDate.ToString() ?? "-")
                .Replace("{{Expired}}", result.SubmitionDate.ToString() ?? "-");

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Landscape,
                    Out = filePath
                },
                Objects = {
                new ObjectSettings() {
                    HtmlContent = htmlContent,
                    WebSettings = {
                        DefaultEncoding = "utf-8",
                        LoadImages = true,
                        Background = true,
                        EnableJavascript = true,
                    },
                    UseLocalLinks = true
                }
            }
            };
            _converter.Convert(doc);

            // Baca file
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            // Tentukan content type berdasarkan ekstensi file
            var fileExtension = Path.GetExtension(filename).ToLowerInvariant();
            string contentType = fileExtension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".avif" => "image/avif",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                ".doc" or ".docx" => "application/msword",
                ".txt" => "text/plain",
                _ => "application/octet-stream" // Default untuk file lain yang tidak terdeteksi
            };

            // Kembalikan file dengan content type yang sesuai
            return File(fileBytes, contentType, filename);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Commissioning>> Create([FromBody] Commissioning request)
        {
            try
            {
                string reqId = string.Empty;
                string module = Module.COMMISSIONING;
                string tipe = TipePengajuan.GetValue(request.SubmissionType!);
                string find = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}";
                // mengambil nomor terakhir
                var cariNomor = _dbcontext.Commissionings.Where(o => o.ReqId!.Contains(find)).OrderByDescending(f => f.CreatedAt).FirstOrDefaultAsync().Result;
                if (cariNomor == null)
                {
                    reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}0001";
                }
                else
                {
                    int no = int.Parse(cariNomor.ReqId!.Substring(cariNomor.ReqId.ToString().Length - 4)) + 1;
                    reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}{no.ToString("D4")}"; ;
                }

                // proses insert or update commissioning
                var commissioning = await _dbcontext.Commissionings.FindAsync(request.Id);
                if (commissioning == null)
                {
                    request.ReqId = reqId;
                    request.CreatedAt = DateTime.Now;
                    _dbcontext.Commissionings.Add(request);
                    await _dbcontext.SaveChangesAsync();
                } else
                {
                    commissioning.RegNo = request.RegNo;
                    commissioning.CommissioningAccess = request.CommissioningAccess;
                    commissioning.EquipmentNo = request.EquipmentNo;
                    commissioning.EquipmentMerk = request.EquipmentMerk;
                    commissioning.EquipmentModel = request.EquipmentModel;
                    commissioning.EquipmentType = request.EquipmentType;
                    commissioning.EquipmentCategory = request.EquipmentCategory;
                    commissioning.EquipmentPlateNo = request.EquipmentPlateNo;
                    commissioning.EquipmentChassis = request.EquipmentChassis;
                    commissioning.EquipmentProductYear = request.EquipmentProductYear;
                    commissioning.EquipmentCompanyName = request.EquipmentCompanyName;
                    commissioning.EquipmentAge = request.EquipmentAge;
                    commissioning.UpdatedBy = request.CreatedBy;
                    commissioning.UpdatedAt = DateTime.Now;
                    _dbcontext.Entry(commissioning).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();
                }
                // =========================================== //

                // save to request approval ==================
                var wf = await _dbcontext.Workflows.Where(o => o.ModuleId == Module.COMMISSIONING).OrderBy(o => o.Level).FirstOrDefaultAsync();
                var requestApv = await _dbcontext.RequestApprovals.Where(o => o.ReqId == request.ReqId).FirstOrDefaultAsync();
                if (requestApv == null)
                {
                    var result = new RequestApproval
                    {
                        ReqId = reqId,
                        WorkflowId = wf!.Id,
                        RequestStatus = StatusApproval.DRAFT,
                        Module = CoreApp.Models.Module.GetName(module),
                        EmployeeId = request.CreatedBy,
                        LevelApproval = wf.Level ?? 0,
                        IsCurrentDocument = true,
                        ActionBy = request.CreatedBy,
                        ActionTime = DateTime.Now,
                        ReqTime = DateTime.Now,
                    };

                    _dbcontext.RequestApprovals.Add(result);
                    await _dbcontext.SaveChangesAsync();
                }
                else
                {
                    requestApv.EmployeeId = request.CreatedBy;
                    requestApv.IsCurrentDocument = true;
                    requestApv.ActionBy = request.CreatedBy;
                    requestApv.ActionTime = DateTime.Now;

                    _dbcontext.Entry(requestApv).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();
                }
                // ======================================= //
                return CreatedAtAction(nameof(Get), new { id = request.Id }, request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                //return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = false });
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _dbcontext.Commissionings.FindAsync(id);
            if (result == null)
            {
                return NotFound(new { Status = StatusCodes.Status404NotFound, Message = StatusCodes.Status404NotFound.ToString(), IsError = false });
            }

            _dbcontext.Commissionings.Remove(result);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
        }

        [Authorize]
        [HttpGet("Documents/{id}")]
        public async Task<IActionResult> GetsDocument(string id)
        {
            try
            {
                var commissioningDocs = await _dbcontext.CommissioningDocs
                    .Where(doc => doc.CommissioningId == id)
                    .GroupBy(doc => doc.DocumentName)
                    .Select(group => group.OrderByDescending(doc => doc.Id).FirstOrDefault())
                    .ToListAsync();

                if (commissioningDocs == null)
                {
                    return NotFound();
                }

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = commissioningDocs });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("inspector/get/{id}")]
        public async Task<IActionResult> GetInspector(string id)
        {
            try
            {
                var result = await _dbcontext.CommissioningInspectors.FindAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("inspector/save")]
        public async Task<IActionResult> SaveInspector([FromBody] CommissioningInspector commissioningInspector)
        {
            try
            {
                _dbcontext.CommissioningInspectors.Add(commissioningInspector);
                await _dbcontext.SaveChangesAsync();

                return CreatedAtAction(nameof(GetInspector), new { id = commissioningInspector.Id}, commissioningInspector);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
