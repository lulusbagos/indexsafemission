using ClosedXML.Excel;
using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using CoreApp.Services;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Linq;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportApprovalController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        //private readonly HanomanDbContext _oneDbContext;
        private readonly OneDbContext _oneDbContext;
        private readonly FtpService _ftpService;
        private IConfiguration _config;

        public ReportApprovalController(AppDbContext appDbContext, OneDbContext context, IConfiguration configuration)
        {
            _dbcontext = appDbContext;
            _oneDbContext = context;
            _config = configuration;
            _ftpService = new FtpService(configuration);
        }

        [HttpGet("employees")]
        public async Task<IActionResult> GetPermitEmployees([FromQuery] string? q, [FromQuery] int? createdCompanyId, [FromQuery] int? createdDepartmentId)
        {
            var query = _dbcontext.VwReportApprovals.AsQueryable();

            if (createdCompanyId.HasValue)
            {
                query = query.Where(o => o.CreatedCompanyId == createdCompanyId.Value);
            }

            if (createdDepartmentId.HasValue)
            {
                query = query.Where(o => o.CreatedDepartmentId == createdDepartmentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                string term = q.Trim().ToLower();
                query = query.Where(o =>
                    ((o.NIK ?? string.Empty).ToLower().Contains(term)) ||
                    ((o.Nama ?? string.Empty).ToLower().Contains(term)));
            }

            var resultList = await query
                .OrderByDescending(o => o.Tanggal)
                .Take(1000)
                .Select(o => new PermitEmployeeDto
                {
                    Id = o.Id,
                    Tanggal = o.Tanggal,
                    Nomor = o.Nomor,
                    Pengajuan = o.Pengajuan,
                    NIK = o.NIK,
                    Nama = o.Nama,
                    Perusahaan = o.Perusahaan,
                    Departemen = o.Departemen,
                    CreatedCompanyId = o.CreatedCompanyId,
                    CreatedDepartmentId = o.CreatedDepartmentId
                })
                .ToListAsync();

            return Ok(new ResponseData<List<PermitEmployeeDto>>
            {
                Status = StatusCodes.Status200OK,
                Message = "Success",
                Data = resultList
            });
        }

        // GET: api/PermitApproval
        [HttpGet("gets/page")]
        public async Task<IActionResult> FilterPermitApprovals([FromQuery] PagingData request)
        {
            try
            {
                var result = new ResponsePaging<List<VwReportApproval>>();
                var session = JsonConvert.DeserializeObject<Users>(request!.Session!);

                if (request == null)
                    return BadRequest("Invalid request.");

                var query = await _dbcontext.VwReportApprovals.Where(o => o.CreatedCompanyId == request.CreatedCompanyId && o.ReqRoleId == request.ReqRoleId).ToListAsync();

                // 🔍 Filter search global (nama, nomor, pengajuan, dll)
                if (!string.IsNullOrEmpty(request.Search))
                {
                    string searchLower = request.Search.ToLower();
                    query = query.Where(p =>
                        p.Nama!.ToLower().Contains(searchLower) ||
                        p.Nomor!.ToLower().Contains(searchLower) ||
                        p.Pengajuan!.ToLower().Contains(searchLower) ||
                        p.Perusahaan!.ToLower().Contains(searchLower)
                        ).ToList();
                }

                // 📅 Filter by range tanggal
                if (!string.IsNullOrEmpty(request.StartDate) && !string.IsNullOrEmpty(request.EndDate))
                {
                    query = query.Where(p => p.Tanggal >= DateTime.Parse(request.StartDate) &&
                                             p.Tanggal <= DateTime.Parse(request.EndDate!)).ToList();
                }

                // Total sebelum paging
                int totalRecords = query.Count();
                int recordsFiltered = query.Count;

                // 📄 Paging
                var data = query
                    .OrderByDescending(p => p.Tanggal)
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                .ToList();

                result = new ResponsePaging<List<VwReportApproval>>
                {
                    Draw = request.Draw,
                    RecordsTotal = totalRecords,
                    RecordsFiltered = totalRecords,
                    Data = data,
                };

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }

        [HttpPost("export/excel")]
        public IActionResult ExportExcel([FromBody] ParameterSearch filter)
        {
            // Query data
            var query = _dbcontext.VwReportApprovals.Where(x => x.ReqRoleId == filter.ReqRoleId).AsQueryable();

            if (!string.IsNullOrEmpty(filter.StrStartDate) && !string.IsNullOrEmpty(filter.StrEndDate))
                query = query.Where(x => x.Tanggal >= DateTime.Parse(filter.StrStartDate) && x.Tanggal <= DateTime.Parse(filter.StrEndDate));

            if (filter.ReqRoleId.HasValue)
                query = query.Where(x => x.ReqRoleId == filter.ReqRoleId.Value);

            if (filter.CreatedCompanyId.HasValue)
                query = query.Where(x => x.CreatedCompanyId == filter.CreatedCompanyId.Value);

            var data = query.OrderByDescending(o => o.Tanggal).ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("PermitApproval");
                // Header
                worksheet.Cell(1, 1).Value = "No";
                worksheet.Cell(1, 2).Value = "Tanggal";
                worksheet.Cell(1, 3).Value = "Pengajuan";
                worksheet.Cell(1, 4).Value = "Nomor";
                worksheet.Cell(1, 5).Value = "Nik";
                worksheet.Cell(1, 6).Value = "Nama";
                worksheet.Cell(1, 7).Value = "Perusahaan";
                worksheet.Cell(1, 8).Value = "Departemen";
                worksheet.Cell(1, 9).Value = "Lavel";
                worksheet.Cell(1, 10).Value = "ReqId";
                worksheet.Cell(1, 11).Value = "Request Status";
                worksheet.Cell(1, 12).Value = "Waktu";
                worksheet.Cell(1, 13).Value = "Note";
                worksheet.Cell(1, 14).Value = "Eksekusi Oleh";
                worksheet.Cell(1, 15).Value = "Eksekusi Waktu";

                int row = 1;
                // Isi data
                for (int i = 0; i < data.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = row;
                    worksheet.Cell(i + 2, 2).Value = data[i].Tanggal?.ToString("yyyy-MM-dd");
                    worksheet.Cell(i + 2, 3).Value = data[i].Pengajuan;
                    worksheet.Cell(i + 2, 4).Value = data[i].Nomor;
                    worksheet.Cell(i + 2, 5).Value = data[i].NIK;
                    worksheet.Cell(i + 2, 6).Value = data[i].Nama;
                    worksheet.Cell(i + 2, 7).Value = data[i].Perusahaan;
                    worksheet.Cell(i + 2, 8).Value = data[i].Departemen;
                    worksheet.Cell(i + 2, 9).Value = data[i].LevelApproval;
                    worksheet.Cell(i + 2, 10).Value = data[i].ReqId;
                    worksheet.Cell(i + 2, 11).Value = data[i].ReqStatus;
                    worksheet.Cell(i + 2, 12).Value = data[i].ReqTime;
                    worksheet.Cell(i + 2, 13).Value = data[i].Notes;
                    worksheet.Cell(i + 2, 14).Value = $"{data[i].ActionByName}-[{data[i].ActionBy}]";
                    worksheet.Cell(i + 2, 14).Value = data[i].ActionTime;
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"PermitApproval-${DateTime.Now.ToString("yyyy-MM-dd-HHmm")}.xlsx");
                }
            }
        }

    }
}
