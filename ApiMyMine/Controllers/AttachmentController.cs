using CoreApp.DBContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CoreApp.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text.Json;
using Newtonsoft.Json;
using CoreApp.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Rewrite;
using CoreApp.Helper;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System.Data;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentController : ControllerBase
    {
        private readonly HanomanDbContext _oneDbcontext;
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public AttachmentController(AppDbContext context, HanomanDbContext oneDbContext, IConfiguration configuration)
        {
            _oneDbcontext = oneDbContext;
            _dbcontext = context;
            _config = configuration;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] string data, [FromForm] IFormFile file, [FromForm] string module)
        {
            DateTime dateTime = DateTime.Now;
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            string filename = string.Empty;
            PermitDoc permitDoc = new PermitDoc();
            CommissioningDoc commissioningDoc = new CommissioningDoc();
            SpecialPermitDoc specialPermitDoc = new SpecialPermitDoc();
            var param = new ParamDynamic<Commissioning>();
            try
            {
                if (module == "PERMIT")
                {
                    permitDoc = JsonConvert.DeserializeObject<PermitDoc>(data)!;
                    filename = $"{permitDoc!.Nik}-{permitDoc.DocumentName}-{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}";
                }
                else if (module == "COMMISSIONING")
                {
                    commissioningDoc = JsonConvert.DeserializeObject<CommissioningDoc>(data)!;
                    filename = $"{commissioningDoc!.EquipmentNo}-{commissioningDoc.DocumentName}-{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}";
                }
                else if (module == "SPECIAL_PERMIT")
                {
                    specialPermitDoc = JsonConvert.DeserializeObject<SpecialPermitDoc>(data)!;
                    filename = $"{specialPermitDoc!.SpecialPermitId}-{specialPermitDoc.DocumentName}-{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}";
                }

                if (permitDoc == null)
                {
                    return BadRequest("Invalid data format.");
                }
            }
            catch (Exception)
            {
                return BadRequest("Invalid JSON format.");
            }

            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value!;
            var filePath = Path.Combine(fileStorageOptions!, module, dateTime.ToString("yyyyMM"), filename); // Tentukan path untuk menyimpan file            
            var directoryPath = Path.GetDirectoryName(filePath); // Mengambil direktori path tanpa nama file

            // Pastikan folder tujuan ada
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath!);
            }

            // Simpan file ke hardisk
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Simpan informasi file dan data tambahan ke database
            try
            {
                if (module == "PERMIT")
                {
                    permitDoc = new PermitDoc
                    {
                        PermitId = permitDoc.PermitId,
                        DocumentName = permitDoc.DocumentName,
                        Filename = filename,
                        FileType = file.ContentType,
                        FilePath = filePath,
                        CreatedAt = DateTime.Now,
                        CreatedBy = permitDoc.CreatedBy,
                    };
                    _dbcontext.PermitDocs.Add(permitDoc);
                    await _dbcontext.SaveChangesAsync();
                    return Ok(new ResponseData<PermitDoc> { Data = permitDoc, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
                } else if (module == "SPECIAL_PERMIT") {
                    specialPermitDoc = new SpecialPermitDoc
                    {
                        SpecialPermitId = specialPermitDoc.SpecialPermitId,
                        DocumentName = specialPermitDoc.DocumentName,
                        Description = specialPermitDoc.Description,
                        FileName = filename,
                        FileType = file.ContentType,
                        FilePath = filePath,
                        CreatedAt = DateTime.Now,
                        CreatedBy = specialPermitDoc.CreatedBy,
                    };
                    _dbcontext.SpecialPermitDocs.Add(specialPermitDoc);
                    await _dbcontext.SaveChangesAsync();
                    return Ok(new ResponseData<SpecialPermitDoc> { Data = specialPermitDoc, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
                } else
                {
                    commissioningDoc = new CommissioningDoc
                    {
                        CommissioningId = commissioningDoc.CommissioningId,
                        DocumentName = commissioningDoc.DocumentName,
                        Filename = filename,
                        FileType = file.ContentType,
                        FilePath = filePath,
                        CreatedAt = DateTime.Now,
                        CreatedBy = commissioningDoc.CreatedBy,
                    };
                    _dbcontext.CommissioningDocs.Add(commissioningDoc);
                    await _dbcontext.SaveChangesAsync();
                    return Ok(new ResponseData<CommissioningDoc> { Data = commissioningDoc, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
                }                
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseData<PermitDoc> { Data = permitDoc, Message = $"{ex.Message}, {ex.InnerException}", Status = StatusCodes.Status400BadRequest });
                //return BadRequest($"Could not save file {ex.Message}, {ex.InnerException}");
            }
        }

        [HttpPost("uploadsimper")]
        public async Task<IActionResult> UploadFileSimper(
            [FromForm] string data,
            [FromForm] IFormFile file,
            [FromForm] string module,
            [FromForm] long SimperId)  // Changed from string to long
        {
            DateTime dateTime = DateTime.Now;

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            SimperDoc? simperDoc;
            try
            {
                simperDoc = JsonConvert.DeserializeObject<SimperDoc>(data)!;
                if (simperDoc == null)
                {
                    return BadRequest("Invalid data format.");
                }
            }
            catch (Exception)
            {
                return BadRequest("Invalid JSON format.");
            }

            // Gunakan SimperId yang dikirim sebagai parameter
            simperDoc.SimperId = SimperId;  // Now both are long
            var createdBy = string.IsNullOrWhiteSpace(simperDoc.CreatedBy)
                ? User?.Identity?.Name ?? HttpContext?.User?.Claims?.FirstOrDefault(c => c.Type == "employeeId")?.Value
                : simperDoc.CreatedBy;
            createdBy ??= "SYSTEM";
            var normalizedDocumentName = (simperDoc.DocumentName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalizedDocumentName))
            {
                normalizedDocumentName = "GENERAL";
            }
            simperDoc.DocumentName = normalizedDocumentName.ToUpperInvariant();
            var moduleFolder = string.IsNullOrWhiteSpace(module) ? "SIMPER" : module.Trim().ToUpperInvariant();

            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value!;
            string filename = $"{simperDoc.SimperId}-{simperDoc.DocumentName}-{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}";

            var directoryPath = Path.Combine(fileStorageOptions!, moduleFolder, dateTime.ToString("yyyyMM"), simperDoc.DocumentName);
            var filePath = Path.Combine(directoryPath, filename);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath!);
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                var record = new SimperDoc
                {
                    SimperId = simperDoc.SimperId,
                    DocumentName = simperDoc.DocumentName,
                    Filename = filename,
                    FileType = file.ContentType,
                    FilePath = filePath,
                    CreatedAt = DateTime.Now,
                    CreatedBy = createdBy
                };

                _dbcontext.SimperDocs.Add(record);
                await _dbcontext.SaveChangesAsync();

                return Ok(new ResponseData<SimperDoc> { Data = record, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseData<SimperDoc> { Data = simperDoc, Message = $"{ex.Message}, {ex.InnerException}", Status = StatusCodes.Status400BadRequest });
            }
        }

        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var result = await _dbcontext.PermitDocs.FindAsync(id);

            // Tentukan path file berdasarkan filename yang diberikan
            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value!;
            string filePath = Path.Combine(fileStorageOptions!, "Permit", DateTime.Now.ToString("yyyyMM"), result!.Filename!);

            // Pastikan file ada
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found.");
            }

            // Baca file dan kirimkan sebagai response
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var fileExtension = Path.GetExtension(filePath).ToLowerInvariant();
            var contentType = fileExtension switch
            {
                ".pdf" => "application/pdf",
                ".doc" or ".docx" => "application/msword",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            return File(fileBytes, contentType, result.Filename);
        }

        [HttpGet("file/byid/{id}")]
        public async Task<IActionResult> GetFile(int id)
        {
            // Mengambil file berdasarkan ID (misalnya dari database)
            var file = await _dbcontext.PermitDocs.FindAsync(id);

            if (file == null)
            {
                return NotFound("File not found.");
            }

            // Memastikan path file valid
            var filePath = file.FilePath;
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound($"File '{file.Filename}' does not exist at path '{filePath}'.");
            }

            try
            {
                // Membaca file sebagai byte array
                var fileBytes = System.IO.File.ReadAllBytes(filePath);

                // Mengembalikan file sebagai response dengan Content-Type sesuai dengan tipe file
                var response = new ResponseData<PermitDoc>
                {
                    Status = 200,
                    Message = "File found",
                    Data = file,
                    File = fileBytes
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while reading the file.", error = ex.Message });
            }
        }

        [HttpGet("file/byfilename/{filename}")]
        public async Task<IActionResult> GetFile(string filename)
        {
            // Tentukan path file
            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value!;
            // string filePath = Path.Combine(fileStorageOptions, "Permit", DateTime.Now.ToString("yyyyMM"), filename);
            string filePath = filename.Replace("~", "\\");

            // Pastikan file ada
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found.");
            }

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

        [HttpPost("card/upload")]
        public async Task<IActionResult> UploadCardPhoto([FromForm] string data, [FromForm] IFormFile file, [FromForm] string fileFor)
        {
            DateTime dateTime = DateTime.Now;
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // Parse JSON "data" untuk mendapatkan NIK, Nama, dan Code
            Karyawan param = new Karyawan();
            try
            {
                param = JsonConvert.DeserializeObject<Karyawan>(data)!;
                if (param == null)
                {
                    return BadRequest("Invalid data format.");
                }
            }
            catch (Exception)
            {
                return BadRequest("Invalid JSON format.");
            }

            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value!;
            string filename = $"{param.NoNik}-{fileFor}-{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}";
            // Tentukan path untuk menyimpan file
            var filePath = Path.Combine(fileStorageOptions!, "CARD", dateTime.ToString("yyyyMM"), filename);
            // Mengambil direktori path tanpa nama file
            var directoryPath = Path.GetDirectoryName(filePath);

            // Pastikan folder tujuan ada
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath!);
            }

            // Simpan file ke hardisk
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                // Simpan informasi file dan data tambahan ke database
                var updated = await _dbcontext.EmployeeCards.Where(o => o.Nik == param.NoNik).FirstOrDefaultAsync();
                if (updated == null)
                {
                    EmployeeCard card = new EmployeeCard();
                    card.Nik = param.NoNik!;
                    card.Fullname = param.NamaLengkap!;
                    if(fileFor == "SCAN_PHOTO")
                    {
                        card.IdCardPhotoScan = filePath;
                    } else if (fileFor == "IDCARD_PHOTO")
                    {
                        card.IdCardPhoto = filePath;
                    } else if (fileFor == "SIMPER_PHOTO")
                    {
                        card.SimperCardPhoto = filePath;
                    }
                    card.CreatedAt = DateTime.Now;

                    _dbcontext.EmployeeCards.Add(card);
                    await _dbcontext.SaveChangesAsync();
                    return Ok(new ResponseData<EmployeeCard> { Data = card, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
                } else
                {                    
                    if (fileFor == "SCAN_PHOTO")
                    {
                        await FileService.DeleteFile(updated.IdCardPhotoScan!);
                        updated.IdCardPhotoScan = filePath;
                    }
                    else if (fileFor == "IDCARD_PHOTO")
                    {
                        await FileService.DeleteFile(updated.IdCardPhoto!);
                        updated.IdCardPhoto = filePath;
                    }
                    else if (fileFor == "SIMPER_PHOTO")
                    {
                        await FileService.DeleteFile(updated.SimperCardPhoto!);
                        updated.SimperCardPhoto = filePath;
                    }
                    updated.UpdatedAt = DateTime.Now;

                    _dbcontext.Entry(updated).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();

                    return Ok(new ResponseData<EmployeeCard> { Data = updated, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseData<EmployeeCard> { Message = $"{ex.Message}, {ex.InnerException}", Status = StatusCodes.Status400BadRequest });
                //return BadRequest($"Could not save file {ex.Message}, {ex.InnerException}");
            }

        }
    }
}
