using AutoMapper.Internal;
using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using CoreApp.Services;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MinePermitController : ControllerBase
    {
        private readonly OneDbContext _oneDbcontext;
        private readonly HanomanDbContext _hanomanDbContext;
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;
        private readonly FtpService _ftpService;

        public MinePermitController(AppDbContext context, HanomanDbContext hanomanContext, OneDbContext oneDbContext, IConfiguration configuration)
        {
            _oneDbcontext = oneDbContext;
            _hanomanDbContext = hanomanContext;
            _dbcontext = context;
            _config = configuration;
            _ftpService = new FtpService(configuration);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Permit>>> Gets()
        {
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = await _dbcontext.Permits.ToListAsync() });
        }

        [Authorize]
        [HttpPost("gets/latest")]
        public async Task<ActionResult<IEnumerable<Permit>>> GetsLatest([FromBody] ParameterRequest parameter)
        {
            try
            {
                var submission = await _dbcontext.Permits
                    .Where(x => x.CreatedCompanyId == parameter.CreatedCompanyId
                        && x.Tanggal.HasValue 
                        && x.Tanggal.Value.Year == parameter.Year
                        && x.Status != "DRAFT"
                        && x.Status != "CLOSED")
                    .ToListAsync();
                if (parameter.RoleId != 2)
                {
                    submission = submission.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }

                List<RequestApprovalDto> readyToPrint = new List<RequestApprovalDto>();
                readyToPrint = await (from ra in _dbcontext.RequestApprovals
                                     join p in _dbcontext.Permits on ra.ReqId equals p.ReqId into gjP
                                     from p in gjP.DefaultIfEmpty()
                                     join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id into gjW
                                     from w in gjW.DefaultIfEmpty()
                                     join r in _dbcontext.Roles on w.RoleId equals r.Id into gjR
                                     from r in gjR.DefaultIfEmpty()
                                     where ra.ReqRoleId == parameter.RoleId
                                     && p.Status != "CLOSED"
                                     && p.Status != "DRAFT"
                                     //&& p.Status != "PRINTED"
                                     && ra.IsCurrentDocument == true
                                     select new RequestApprovalDto
                                     {
                                         RequestApprovalId = ra.Id,
                                         Nomor = ra.Nomor,
                                         ReqId = ra.ReqId,
                                         ReqTime = ra.ReqTime,
                                         Module = ra.Module,
                                         EmployeeId = ra.EmployeeId,
                                         RequestStatus = ra.RequestStatus,
                                         StatusApproval = ra.StatusApproval,
                                         WorkflowId = ra.WorkflowId,
                                         WorkflowName = w.WorkflowName,
                                         RoleId = w.RoleId,
                                         RoleName = r.RoleName,
                                         IdPerusahaan = p.CompanyId,
                                         Perusahaan = p.Perusahaan,
                                         Nama = p.Nama,
                                         DocId = p.Id,
                                         DocIdString = "",
                                         Tanggal = p.Tanggal,
                                         Status = p.Status,
                                         Pengajuan = p.Pengajuan,
                                         TipePengajuan = p.TipePengajuan,
                                         Nik = p.Nik,
                                         IdDepartemen = p.IdPerusahaan,
                                         Departemen = p.Departemen,
                                         IsByDepartment = w.IsByDepartment,
                                         IsCurrentDocument = ra.IsCurrentDocument,
                                         Level = ra.LevelApproval,
                                         IsApproveIc = w.IsApproveIc ?? false,
                                         CreatedCompanyId = p.CreatedCompanyId,
                                         CreatedDepartmentId = p.CreatedDepartmentId,
                                     }).Where(o => o.Pengajuan != null
                                        && o.RequestStatus == StatusApproval.READY_TO_PRINT
                                        && o.CreatedCompanyId == parameter.CreatedCompanyId
                                        && o.ReqTime.HasValue && o.ReqTime.Value.Year == parameter.Year
                                     ).OrderByDescending(o => o.ReqTime).Take(parameter.Limit ?? 5).ToListAsync();
                if (parameter.RoleId != 2)
                {
                    readyToPrint = readyToPrint.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }

                /*var readyToPrint = await _dbcontext.RequestApprovals
                    .Where(x => x.RequestStatus == StatusApproval.READY_TO_PRINT
                        && x.CreatedCompanyId == parameter.CreatedCompanyId && x.ReqRoleId == parameter.RoleId
                        && x.ReqTime.HasValue && x.ReqTime.Value.Year == parameter.Year
                        && x.IsCurrentDocument == true)
                    .OrderByDescending(o => o.Id).Take(parameter.Limit ?? 10).ToListAsync();

                if (parameter.RoleId != 2)
                {
                    readyToPrint = readyToPrint.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }*/

                var printed = await _dbcontext.RequestApprovals.Where(x => x.RequestStatus == StatusApproval.PRINTED
                        && x.CreatedCompanyId == parameter.CreatedCompanyId && x.ReqRoleId == parameter.RoleId
                        && x.ReqTime.HasValue && x.ReqTime.Value.Year == parameter.Year
                        && x.IsCurrentDocument == true)
                    .OrderByDescending(o => o.Id).Take(parameter.Limit ?? 10).ToListAsync();
                if (parameter.RoleId != 2)
                {
                    printed = printed.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }

                return Ok(new { 
                    Status = StatusCodes.Status200OK, 
                    Message = "Success", 
                    Data = new
                    {
                        Request = submission.OrderByDescending(o => o.Id).Take(parameter.Limit ?? 10),
                        ReadyToPrint = readyToPrint,
                        Printed = printed,
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Status = StatusCodes.Status400BadRequest, IsError = true });
                throw;
            }
            
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<PermitDto>>> Gets([FromQuery] PagingData pagingData)
        {
            try
            {
                List<int> mainContractor = new List<int> { 1, 3, 4, 5, 42 };
                var response = new ResponsePaging<List<PermitDto>>();

                if (pagingData.PageNumber <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalPermit = await _dbcontext.Permits.CountAsync();

                IQueryable<Permit> permitQuery = _dbcontext.Permits;
                IQueryable<RequestApproval> requestQuery = _dbcontext.RequestApprovals;
                IQueryable<Workflow> workflowQuery = _dbcontext.Workflows;
                IQueryable<Roles> roleQuery = _dbcontext.Roles;


                // Perform join with Company table based on perusahaan (permit.perusahaan = company.code)
                /*var queryWithJoin = from permit in permitQuery
                                    join company in _dbcontext.Companies on permit.CompanyId equals company.Id into companyJoin
                                    from company in companyJoin.DefaultIfEmpty()  // Left join to include all permits even without company match
                                    select new
                                    {
                                        Permit = permit,
                                        Company = company
                                    };*/

                var queryWithJoin = (from p in permitQuery.Where(o => o.CreatedCompanyId == pagingData.CreatedCompanyId)
                                     join ra in requestQuery on p.ReqId equals ra.ReqId into raGroup
                                     from ra in raGroup.DefaultIfEmpty()  // Left join
                                     join w in workflowQuery on ra.WorkflowId equals w.Id into wGroup
                                     from w in wGroup.DefaultIfEmpty()  // Left join
                                     join r in roleQuery on w.RoleId equals r.Id into rGroup
                                     from r in rGroup.DefaultIfEmpty()  // Left join
                                     where ra == null || (ra.IsCurrentDocument == true && ra.EmployeeId!.ToUpper() == p.Nik!.ToUpper())
                                     //&& p.CreatedCompanyId == p.CompanyId
                                     && p.CreatedCompanyId == pagingData.CreatedCompanyId
                                     select new PermitDto
                                     {
                                         Id = p.Id,
                                         Pengajuan = p.Pengajuan,
                                         TipePengajuan = p.TipePengajuan,
                                         Tanggal = p.Tanggal,
                                         Nomor = p.Nomor,
                                         ReqId = p.ReqId,
                                         Status = p.Status,
                                         Nik = p.Nik,
                                         Nama = p.Nama,
                                         Perusahaan = p.Perusahaan,
                                         Departemen = p.Departemen,
                                         DepartmentId = p.IdDepartemen,
                                         MulaiKerja = p.MulaiKerja,
                                         WorkflowId = ra.WorkflowId,
                                         WorkflowName = w.WorkflowName,
                                         LevelApproval = ra.LevelApproval,
                                         RoleId = w.RoleId,
                                         RoleName = r.RoleName,
                                         CompanyId = p.CompanyId,
                                         CreatedCompanyId = p.CreatedCompanyId,
                                         CreatedDepartmentId = p.CreatedDepartmentId,
                                     }).ToList();

                var permitContractor = queryWithJoin.Where(o => o.CreatedCompanyId == pagingData.CreatedCompanyId
                    && o.CompanyId != pagingData.CompanyId && o.CreatedDepartmentId == pagingData.CreatedDepartmentId).OrderBy(o => o.Nama).ToList();
                if (pagingData.RoleId != 2)
                {
                    queryWithJoin = queryWithJoin.Where(o => o.DepartmentId == pagingData.CreatedDepartmentId && o.CompanyId == pagingData.CompanyId)
                        .OrderBy(o => o.Nama).ToList();
                }

                var finalQuery = queryWithJoin.Concat(permitContractor);
                // Apply search if provided
                if (!string.IsNullOrEmpty(pagingData.ReqStatus))
                {
                    finalQuery = finalQuery.Where(f => f.Status == pagingData.ReqStatus).ToList();
                }

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    /*queryWithJoin = queryWithJoin.Where(x =>
                        x.Permit.Nomor.Contains(pagingData.Search) ||
                        x.Permit.Nik.Contains(pagingData.Search) ||
                        x.Permit.Nama.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.Permit.Status.ToLower().Contains(pagingData.Search.ToLower()) ||
                        (x.Company != null && x.Company.CompanyName.Contains(pagingData.Search))); // Search on CompanyName*/
                    /*finalQuery = finalQuery.Where(x =>
                        x.Nomor!.Contains(pagingData.Search) ||
                        x.Nik!.Contains(pagingData.Search) ||
                        x.Nama!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.Status!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.Perusahaan!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.Departemen!.ToLower().Contains(pagingData.Search.ToLower())).ToList(); // Search on CompanyName*/
                    finalQuery = finalQuery.Where(x =>
                        //x.Nomor!.Contains(pagingData.Search) ||
                        x.Nik!.Contains(pagingData.Search) ||
                        x.Nama!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.Perusahaan!.ToLower().Contains(pagingData.Search.ToLower())
                        //x.Status!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        //x.CreatedCompanyId == pagingData.CreatedCompanyId ||
                        //x.CreatedDepartmentId == pagingData.CreatedDepartmentId
                        ).ToList(); // Search on CompanyName
                }

                // Get the total count after search filter
                totalPermit = finalQuery.Count();

                // Apply pagination
                var pagedResult = finalQuery.OrderByDescending(o => o.Id)
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                    .OrderByDescending(o => o.Id)
                    .Take(pagingData.PageSize)
                    .ToList();

                // List<Permit> permits = new List<Permit>();
                // Convert the result to list of Permit objects and also include CompanyName
                /*permits = pagedResult.Select(x => {
                    x.NamaPerusahaan = x.Company?.CompanyName; // Set the NamaPerusahaan property from CompanyName
                    return x.Permit;
                }).ToList();*/

                response = new ResponsePaging<List<PermitDto>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalPermit,
                    RecordsFiltered = totalPermit,
                    Data = pagedResult,
                    IsError = false
                };

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Permit>> Get(int id)
        {
            try
            {
                //string key = "youaremyangelinmyheart99";  // Key harus 24 karakter untuk AES-192
                string key = "youaremyangel123"; // Key harus 16 karakter
                string iv = "1234567890123456";  // IV harus 16 karakter
                var permit = await _dbcontext.Permits.FindAsync(id);

                if (permit == null)
                {
                    return NotFound();
                }
                permit.InductionLink = $"{_config.GetSection("link_induksi").Value!}/{id}";

                RequestApproval? requestApproval1 = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId && o.RequestStatus != "READY_TO_PRINT").OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                RequestApproval requestApproval = requestApproval1!;
                if (requestApproval != null) {
                    string encrypt = $"{permit.Nik}~{requestApproval.ActionBy}~{requestApproval.ActionByName}~{requestApproval.ActionTime}";
                    // permit.QrCodeFront = EncryptionHelper.Encrypt(encrypt, key, iv);
                    /*permit.QrCodeFront = EncryptionHelper.Encrypt("0011994032114062023", key, iv);
                    permit.QrCodeBack = EncryptionHelper.Encrypt("23051670785~2025-02-23 10:34:42", key, iv);*/
                    var result = (from p in _oneDbcontext.Personals
                                  join e in _oneDbcontext.Employees on p.IdPersonal equals e.IdPersonal
                                  join c in _oneDbcontext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                  where e.NoNik == permit.Nik
                                  select new
                                  {
                                      Personal = p,
                                      Karyawan = e,
                                      Perusahaan = c
                                  }).FirstOrDefault();
                    if (result != null)
                    {
                        permit.QrCodeFront = string.Concat(result!.Perusahaan.IdPerusahaan, result.Personal.TglLahir?.ToString("yyyyMMdd"), result.Karyawan.Doh?.ToString("ddMMyyyy"), result.Personal.NamaLengkap!.Substring(0, 3));
                        result!.Karyawan.QrCodeFront = permit.QrCodeFront;//EncryptionHelper.Encrypt(qr, key, iv);

                        permit.QrCodeBack = $"{requestApproval.ActionBy}~{requestApproval.ActionTime}";
                        result.Karyawan.QrCodeBack = EncryptionHelper.Encrypt(permit.QrCodeBack, key, iv);
                    }
                }

                var vw = await _oneDbcontext.Employees.Where(o => o.NoNik == permit.Nik).FirstOrDefaultAsync();

                var responseOneDb = await (from p in _oneDbcontext.Personals
                                           join k in _oneDbcontext.Employees on p.IdPersonal equals k.IdPersonal
                                           where k.NoNik == permit.Nik
                                           select new EmployeeDto
                                           {
                                               PersonalId = p.IdPersonal,
                                               EmployeeId = k.NoNik,
                                               FullName = p.NamaLengkap,
                                               UrlFile = p.UrlPendukung,
                                               UrlFilePath = "/home/onedb_kary/karyawan/" + EncryptionHelper.ToMD5(p.IdPersonal.ToString()) + "/" + p.UrlPendukung,
                                           }).FirstOrDefaultAsync();

                if (responseOneDb != null)
                {
                    string pathSupport1 = responseOneDb.UrlFilePath!;
                    string pathSupport2 = $"/home/onedb_kary/pendukung/{vw!.IdMPerusahaan}/{responseOneDb.UrlFile}";

                    responseOneDb.UrlFilePath = await _ftpService.FileExistsAsync(pathSupport1) ? pathSupport1 :
                      await _ftpService.FileExistsAsync(pathSupport2) ? pathSupport2 : "NOT_FOUND";

                    permit.OneDbEmployee = responseOneDb;

                    var responseOneDbMcu = await _oneDbcontext.Mcus.Where(o => o.IdPersonal == responseOneDb!.PersonalId).ToListAsync();
                    if (responseOneDbMcu != null)
                    {
                        permit.OneDbMcus = responseOneDbMcu;
                        foreach (var item in responseOneDbMcu)
                        {
                            string pathMcu1 = $"/home/onedb_kary/karyawan/{EncryptionHelper.ToMD5(item.IdPersonal.ToString())}/{item.UrlFile}";
                            string pathMcu2 = $"/home/onedb_kary/mcu/{vw.IdMPerusahaan}/{item.UrlFile}";
                            var xx = await _oneDbcontext.McuJenis.Where(o => o.IdMcuJenis == item.IdMcuJenis).FirstOrDefaultAsync();
                            item.HasilMcu = xx!.McuJenis;
                            item.UrlFilePath = await _ftpService.FileExistsAsync(pathMcu1) ? pathMcu1 : await _ftpService.FileExistsAsync(pathMcu2) ? pathMcu2 : "NOT_FOUND";
                        }
                    }
                }

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }

        }

        [Authorize]
        [HttpGet("Documents/{id}")]
        public async Task<ActionResult<List<PermitDoc>>> GetsDocument(int id)
        {
            try
            {
                // var permit = await _dbcontext.PermitDocs.Where(o => o.PermitId == id).GroupBy(o => o.DocumentName).ToListAsync();
                var permit = await _dbcontext.PermitDocs
                    .Where(doc => doc.PermitId == id)
                    .GroupBy(doc => doc.DocumentName)
                    .Select(group => group.OrderByDescending(doc => doc.Id).FirstOrDefault())
                    .ToListAsync();

                if (permit == null)
                {
                    return NotFound();
                }

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("get/nik/{nik}")]
        public async Task<ActionResult<List<Permit>>> GetByNik(string nik)
        {
            var permit = await _dbcontext.Permits.Where(o => o.Nik == nik).OrderByDescending(o => o.Id).FirstOrDefaultAsync();

            if (permit == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
        }

        [Authorize]
        [HttpGet("gets/nik/{nik}")]
        public async Task<ActionResult<List<Permit>>> GetsByNik(string nik)
        {
            var permit = await _dbcontext.Permits.Where(o => o.Nik == nik).ToListAsync();

            if (permit == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
        }

        [Authorize]
        [HttpGet("gets/ktp/{ktp}")]
        public async Task<ActionResult<List<Permit>>> GetsByKtp(string ktp)
        {
            var permit = await _dbcontext.Permits.Where(o => o.Ktp == ktp || o.Nik == ktp).ToListAsync();

            if (permit == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Permit request)
        {
            var permit = new Permit
            {
                Tanggal = request.Tanggal,
                Nomor = request.Nomor,
                Status = request.Status,
                Pengajuan = request.Pengajuan,
                TipePengajuan = request.TipePengajuan,
                IdPerusahaan = request.IdPerusahaan,
                Perusahaan = request.Perusahaan,
                Nik = request.Nik,
                Nama = request.Nama,
                Email = request.Email,
                EmailPribadi = request.EmailPribadi,
                IdDepartemen = request.IdDepartemen,
                Departemen = request.Departemen,
                IdJabatan = request.IdJabatan,
                Jabatan = request.Jabatan,
                Posisi = request.Posisi,
                MulaiKerja = request.MulaiKerja,
                // AkhirKerja = request.AkhirKerja ?? null,
                Ktp = request.Ktp,
                TglLahir = request.TglLahir,
                TmpLahir = request.TmpLahir,
                Kelamin = request.Kelamin,
                Alamat = request.Alamat,
                Warganegara = request.Warganegara,
                Negara = request.Negara,
                Provinsi = request.Provinsi,
                Kabupaten = request.Kabupaten,
                Kecamatan = request.Kecamatan,
                Kelurahan = request.Kelurahan,
                Agama = request.Agama,
                Pernikahan = request.Pernikahan,
                Darah = request.Darah,
                NoHp = request.NoHp,
                NoWa = request.NoWa,
                KontakNama = request.KontakNama,
                KontakHubungan = request.KontakHubungan,
                KontakDarurat = request.KontakDarurat,
                Pendidikan = request.Pendidikan,
                EmployeeId = request.EmployeeId,
                AksesLokasi = request.AksesLokasi,
                CompanyId = request.CompanyId,
                CreatedCompanyId = request.CreatedCompanyId,
                CreatedDepartmentId = request.CreatedDepartmentId,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.UtcNow,
            };

            try
            {
                string reqId = "";
                string module = CoreApp.Models.Module.PERMIT;
                string tipe = CoreApp.Models.TipePengajuan.GetValue(permit.TipePengajuan!);
                string find = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}";
                // mengambil nomor terakhir
                var cariNomor = _dbcontext.Permits.Where(o => o.ReqId!.Contains(find)).OrderByDescending(f => f.Id).FirstOrDefaultAsync().Result;
                if (cariNomor == null)
                {
                    reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}0001";
                } else
                {
                    int no = int.Parse(cariNomor.ReqId!.Substring(cariNomor.ReqId.ToString().Length - 4)) + 1;
                    reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}{no.ToString("D4")}"; ;
                }
                // ========================================= //

                // generate no reg
                string noReg = "";
                var company = await _oneDbcontext.VwMPrs.Where(o => o.IdPerusahaan == request.CreatedCompanyId).FirstOrDefaultAsync();
                string code = (tipe == "1" ? "PB" : "PP");
                if (company != null) {
                    if (company!.IdParent == 0)
                    {
                        noReg = $"IC/{code}/{DateTime.Now.Year}{DateTime.Now.Month.ToString("D2")}";

                    } else
                    {
                        noReg = $"IC-{company.KodePerusahaan!.Replace("PT", "").Replace("PT.", "").Trim()}/{code}/{DateTime.Now.Year}{DateTime.Now.Month.ToString("D2")}";
                    }

                    var prm = await _dbcontext.Permits.Where(o => o.Nomor!.Contains(noReg)).OrderByDescending(o => o.Nomor).FirstOrDefaultAsync();
                    if (prm != null)
                    {
                        int no = int.Parse(prm.Nomor!.Substring(prm.Nomor.ToString().Length - 4)) + 1;
                        noReg = $"{noReg}-{no.ToString("D4")}";
                    } else
                    {
                        noReg = $"{noReg}-0002";
                    }
                } else
                {
                    return NotFound("Company Not Found");
                }
                // ========================================= //

                // insert to Permit
                permit.Nomor = noReg;
                permit.ReqId = reqId;
                _dbcontext.Permits.Add(permit);
                await _dbcontext.SaveChangesAsync();
                // ========================================= //

                // save to request approval
                var wf = await _dbcontext.Workflows.Where(o => o.ModuleId == CoreApp.Models.Module.PERMIT).OrderBy(o => o.Level).FirstOrDefaultAsync();
                var result = new RequestApproval
                {
                    Nomor = noReg,
                    ReqId = reqId,
                    WorkflowId = wf!.Id,
                    RequestStatus = StatusApproval.DRAFT,
                    Module = CoreApp.Models.Module.GetName(module),
                    EmployeeId = request.Nik,
                    LevelApproval = wf.Level ?? 0,
                    IsCurrentDocument = true,
                    ActionBy = request.CreatedBy,
                    ActionTime = DateTime.Now,
                    ReqTime = DateTime.Now,
                    CreatedCompanyId = request.CreatedCompanyId,
                    CreatedDepartmentId = request.CreatedDepartmentId,
                };

                _dbcontext.RequestApprovals.Add(result);
                await _dbcontext.SaveChangesAsync();
                // ======================================= //

                return CreatedAtAction(nameof(Get), new { id = permit.Id }, permit);
                //return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = CreatedAtAction(nameof(Get), new { id = permit.Id }, permit) });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Permit request)
        {
            var permit = await _dbcontext.Permits.FindAsync(id);
            if (permit == null)
            {
                return NotFound();
            }

            permit.Tanggal = request.Tanggal;
            permit.Nomor = request.Nomor;
            permit.ReqId = request.ReqId;
            permit.Status = request.Status;
            permit.Pengajuan = request.Pengajuan;
            permit.TipePengajuan = request.TipePengajuan;
            permit.AksesLokasi = request.AksesLokasi;
            permit.IdPerusahaan = request.IdPerusahaan;
            permit.Perusahaan = request.Perusahaan;
            permit.Nik = request.Nik;
            permit.Nama = request.Nama;
            permit.Email = request.Email;
            permit.IdDepartemen = request.IdDepartemen;
            permit.Departemen = request.Departemen;
            permit.Jabatan = request.Jabatan;
            permit.Posisi = request.Posisi;
            permit.MulaiKerja = request.MulaiKerja;
            permit.AkhirKerja = request.AkhirKerja ?? null;
            permit.Ktp = request.Ktp;
            permit.TglLahir = request.TglLahir;
            permit.TmpLahir = request.TmpLahir;
            permit.Kelamin = request.Kelamin;
            permit.Alamat = request.Alamat;
            permit.Warganegara = request.Warganegara;
            permit.Negara = request.Negara;
            permit.Provinsi = request.Provinsi;
            permit.Kabupaten = request.Kabupaten;
            permit.Kecamatan = request.Kecamatan;
            permit.Kelurahan = request.Kelurahan;
            permit.Agama = request.Agama;
            permit.Pernikahan = request.Pernikahan;
            permit.Pendidikan = request.Pendidikan;
            permit.Darah = request.Darah;
            permit.NoHp = request.NoHp;
            permit.NoWa = request.NoWa;
            permit.KontakNama = request.KontakNama;
            permit.KontakHubungan = request.KontakHubungan;
            permit.KontakDarurat = request.KontakDarurat;
            permit.EmployeeId = request.EmployeeId;
            permit.CompanyId = request.CompanyId;
            permit.UpdatedBy = request.UpdatedBy;
            permit.UpdatedAt = DateTime.UtcNow;
            permit.CreatedCompanyId = request.CreatedCompanyId;
            permit.CreatedDepartmentId = request.CreatedDepartmentId;


            try
            {
                _dbcontext.Entry(permit).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                // save to request approval
                string module = CoreApp.Models.Module.PERMIT;
                var wf = await _dbcontext.Workflows.Where(o => o.ModuleId == CoreApp.Models.Module.PERMIT).OrderBy(o => o.Level).FirstOrDefaultAsync();
                var reqApr = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId).FirstOrDefaultAsync();
                if (reqApr == null)
                {
                    var result = new RequestApproval
                    {
                        Nomor = permit.Nomor,
                        ReqId = permit.ReqId,
                        WorkflowId = wf!.Id,
                        RequestStatus = StatusApproval.DRAFT,
                        Module = CoreApp.Models.Module.GetName(module),
                        EmployeeId = request.Nik,
                        LevelApproval = wf.Level ?? 0,
                        IsCurrentDocument = true,
                        ActionBy = request.CreatedBy,
                        ActionTime = DateTime.Now,
                        ReqTime = DateTime.Now,
                        CreatedCompanyId = request.CreatedCompanyId,
                    };

                    _dbcontext.RequestApprovals.Add(result);
                    await _dbcontext.SaveChangesAsync();
                } else
                {
                    reqApr.EmployeeId = permit.Nik;
                    reqApr.IsCurrentDocument = true;
                    reqApr.ActionBy = permit.CreatedBy;
                    reqApr.ActionTime = DateTime.Now;

                    _dbcontext.Entry(reqApr).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();
                }
                // ======================================= //

                return Ok(permit);
                //return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest(ex.Message);
            }

        }

        [Authorize]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var permitDoc = await _dbcontext.PermitDocs.Where(o => o.PermitId == id).ToListAsync();
            if (permitDoc.Count > 0)
            {

            }
            var permit = await _dbcontext.Permits.FindAsync(id);
            if (permit == null)
            {
                return NotFound();
            }

            try
            {
                _dbcontext.Permits.Remove(permit);
                await _dbcontext.SaveChangesAsync();

                // return NoContent();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("scan")]
        public async Task<IActionResult> GetScan([FromBody] ParameterScan param)
        {
            try
            {
                string key = "youaremyangel123"; // Key harus 16 karakter
                string iv = "1234567890123456";  // IV harus 16 karakter
                string encryptResult = param.Code;//EncryptionHelper.Decrypt(param.Code, key, iv);
                string[] encriptResults = encryptResult.Split('~');
                if (encriptResults.Length > 1)
                {
                    string nik = encriptResults[0];
                    string time = encriptResults[1];
                    return Ok("");
                } else
                {
                    /*var karyawanList = (from k in _hanomanDbContext.Karyawans
                        join p in _oneDbcontext.Perusahaans on k.NamaPerusahaan equals p.NamaPerusahaan
                        select new
                        {
                            Karyawan = k,
                            Perusahaan = p
                        }).ToList()  // Execute query first, then filter on client side
                        .Where(item => string.Concat(item.Perusahaan.IdPerusahaan, item.Karyawan.TglLahir?.ToString("yyyyMMdd"), item.Karyawan.Doh?.ToString("ddMMyyyy"), item.Karyawan.NamaLengkap?.Substring(0, 3)) == encryptResult)
                        .ToList();*/
                    var karyawans = await _hanomanDbContext.Karyawans.ToListAsync();
                    var perusahaans = await _oneDbcontext.Perusahaans.ToListAsync();

                    var karyawanList = (from k in karyawans
                                        join p in perusahaans on k.NamaPerusahaan equals p.NamaPerusahaan
                                        select new
                                        {
                                            Karyawan = k,
                                            Perusahaan = p
                                        }).ToList()
                        .Where(item => string.Concat(item.Perusahaan.IdPerusahaan,
                                                     item.Karyawan.TglLahir?.ToString("yyyyMMdd"),
                                                     item.Karyawan.Doh?.ToString("ddMMyyyy"),
                                                     item.Karyawan.NamaLengkap?.Substring(0, 3)) == encryptResult)
                        .ToList();


                    if (karyawanList.Count() > 0)
                    {
                        var employeeCard = await _dbcontext.EmployeeCards.Where(o => o.Nik == karyawanList!.FirstOrDefault()!.Karyawan.NoNik).FirstOrDefaultAsync();
                        var permit = await _dbcontext.Permits.Where(p => p.Nik == karyawanList!.FirstOrDefault()!.Karyawan.NoNik
                            && (p.Status == StatusApproval.CLOSED || p.Status == StatusApproval.PRINTED || p.Status == StatusApproval.READY_TO_PRINT)).FirstOrDefaultAsync();

                        Simper simper = new Simper();
                        if (permit != null)
                        {
                            Simper? simper1 = await _dbcontext.Simpers.Where(s => s.PermitId == permit.Id
                                                            && (s.Status == StatusApproval.READY_TO_PRINT
                                                            || s.Status == StatusApproval.CLOSED
                                                            || s.Status == StatusApproval.PRINTED)).FirstOrDefaultAsync();
                            simper = simper1!;
                        }

                        var result = karyawanList.Select(item => new
                        {
                            item.Karyawan,
                            item.Perusahaan,
                            Permit = permit,
                            Simper = simper,
                            EmployeeCard = employeeCard,
                        }).ToList();

                        return Ok(new
                        {
                            IsError = false,
                            Message = "success",
                            Data = result
                        });
                    } else
                    {
                        return NotFound(new
                        {
                            IsError = true,
                            Message = "Employee Not Found",
                            Data = ""
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /*[Authorize]
        [HttpPost("scan")]
        public async Task<IActionResult> GetScan([FromBody] ParameterScan param)
        {
            try
            {
                string key = "youaremyangel123"; // Key harus 16 karakter
                string iv = "1234567890123456";  // IV harus 16 karakter
                string encryptResult = EncryptionHelper.Decrypt(param.Code, key, iv);
                Permit permit = new Permit();
                Simper simper = new Simper();
                RequestApproval requestApproval = new RequestApproval();
                string[] code_descrypt = encryptResult.Split('~');
                if (code_descrypt.Length == 0)
                {
                    permit = await _dbcontext.Permits.Where(obj => obj.Nik == encryptResult).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                    if (permit != null)
                    {
                        requestApproval = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId && o.RequestStatus != "READY_TO_PRINT").OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                        simper = await _dbcontext.Simpers.Where(o => o.PermitId == permit.Id).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                    }
                } else
                {
                    permit = await _dbcontext.Permits.Where(obj => obj.Nik == code_descrypt[0]).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                    if (permit != null)
                    {
                        requestApproval = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId && o.RequestStatus != "READY_TO_PRINT" && o.RequestStatus == "APPROVED").OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                        simper = await _dbcontext.Simpers.Where(o => o.PermitId == permit.Id).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                    }
                }

                return Ok(new ResponseScanDto<Permit, RequestApproval, Simper>
                {
                    Identity = permit,
                    Approval = requestApproval ?? null,
                    Simper = simper,
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }*/

        [Authorize]
        [HttpGet("scan/sign/{code}")]
        public async Task<IActionResult> GetScanSign(string code)
        {
            try
            {
                string key = "youaremyangel123"; // Key harus 16 karakter
                string iv = "1234567890123456";  // IV harus 16 karakter
                string code_result = EncryptionHelper.Decrypt(code, key, iv);
                string[] code_desc = code_result.Split("~");
                Permit? permit1 = await _dbcontext.Permits.Where(obj => obj.Nik == code_desc[0]).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                Permit permit = permit1!;
                RequestApproval requestApproval = new RequestApproval();
                Simper simper = new Simper();
                if (permit != null)
                {
                    RequestApproval? requestApproval1 = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId && o.RequestStatus != "READY_TO_PRINT" && o.RequestStatus == "APPROVED").OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                    requestApproval = requestApproval1!;
                    Simper? simper1 = await _dbcontext.Simpers.Where(o => o.PermitId == permit.Id).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                    simper = simper1;
                }

                return Ok(new ResponseScanDto<Permit, RequestApproval, Simper>
                {
                    Identity = permit!,
                    Approval = requestApproval!,
                    Simper = simper!,
                    SignCode = EncryptionHelper.Decrypt(code, key, iv),
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("check")]
        public async Task<IActionResult> CheckData(PermitDto permitDto)
        {
            try
            {
                var personal = await _oneDbcontext.Personals.Where(o => o.IdPersonal == permitDto.Id).FirstOrDefaultAsync();
                if (personal == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Data personal not found or not entered, please continue" });
                }
                var karyawan = await _oneDbcontext.Employees.Where(o => o.IdPersonal == personal.IdPersonal).FirstOrDefaultAsync();
                if (karyawan == null) {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Data karyawan not found or not entered, please continue" });
                }
                var response = await _dbcontext.Permits.Where(o => o.Nik == karyawan.NoNik).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                if (response == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "data not found or not entered, please continue" });
                }

                if (response.Status == "WAITING" || response.Status == "DRAFT")
                {
                    return Ok(new { Status = StatusCodes.Status302Found, Message = "This request has been made and is in the approval process." });
                } else
                {
                    if (permitDto.Pengajuan == "MINE_PERMIT_TEMPORARY")
                    {
                        if (response.Status != "CANCELED")
                        {
                            return Ok(new { Status = StatusCodes.Status302Found, Message = "This request has been submitted for a temporary permit, please submit a new permit" });
                        } else
                        {
                            return Ok(new { Status = StatusCodes.Status302Found, Message = "" });
                        }                            
                    } else
                    {
                        return Ok(new { Status = StatusCodes.Status302Found, Message = "" });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
        }

        [HttpGet("kantin/scan/{qrcode}")]
        public async Task<IActionResult> KantinScan(string qrcode)
        {
            try
            {
                string encryptResult = qrcode;
                string[] encriptResults = encryptResult.Split('~');
                if (encriptResults.Length > 1)
                {
                    string nik = encriptResults[0];
                    string time = encriptResults[1];
                    return Ok("");
                }
                else
                {
                    var result = await (from p in _oneDbcontext.Personals
                                        join e in _oneDbcontext.Employees on p.IdPersonal equals e.IdPersonal
                                        join cm in _oneDbcontext.MPerusahaans on e.IdMPerusahaan equals cm.IdMPerusahaan
                                        join c in _oneDbcontext.Perusahaans on cm.IdPerusahaan equals c.IdPerusahaan
                                        from d in _oneDbcontext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                        from pos in _oneDbcontext.Positions.Where(a => a.IdPosisi == e.IdPosisi).DefaultIfEmpty() // LEFT JOIN
                                        from l in _oneDbcontext.Levels.Where(a => a.IdLevel == e.IdLevel).DefaultIfEmpty()
                                        where cm.IdMPerusahaan == e.IdMPerusahaan
                                        && cm.IdPerusahaan == c.IdPerusahaan
                                        && cm.IdPerusahaan == pos.IdPerusahaan
                                        && cm.IdPerusahaan == d.IdPerusahaan
                                        select new
                                        {
                                            NoNik = e.NoNik,
                                            NamaLengkap = p.NamaLengkap,
                                            TglLahir = p.TglLahir,
                                            Doh = e.Doh,
                                            IdPerusahaan = c.IdPerusahaan,
                                            NamaPerusahaan = c.NamaPerusahaan,
                                            IdDepartment = d.Id,
                                            Depart = d.NamaDepartemen,
                                            Level = l.NamaLevel,
                                            Posisi = pos.NamaPosisi,
                                        }).ToListAsync();
                    result = result.Where(item => string.Concat(item.IdPerusahaan,
                                                     item.TglLahir?.ToString("yyyyMMdd"),
                                                     item.Doh?.ToString("ddMMyyyy"),
                                                     item.NamaLengkap?.Substring(0, 3)) == encryptResult).ToList();
                    if (result.Count > 0)
                    {
                        return Ok(new { Status = StatusCodes.Status200OK, Message = "Valid", Data = result });
                    } else
                    {
                        return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Data permit or employee not found !!!" });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
                throw;
            }
        }

        [Authorize]
        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel(PermitDto dto)
        {
            try
            {
                var permit = await _dbcontext.Permits.FindAsync(dto.Id);
                permit.Status = StatusApproval.CANCELED;
                _dbcontext.Entry(permit).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                /*var ra = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                if (ra != null)
                {
                    ra.IsCurrentDocument = false;

                    _dbcontext.Entry(ra).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();
                }*/
                await _dbcontext.RequestApprovals
                    .Where(o => o.ReqId == permit.ReqId)
                    .ExecuteUpdateAsync(updates =>
                        updates.SetProperty(u => u.IsCurrentDocument, false)
                    );


                // save to request approval
                var wf = await _dbcontext.Workflows.Where(o => o.ModuleId == CoreApp.Models.Module.PERMIT).OrderBy(o => o.Level).FirstOrDefaultAsync();
                var result = new RequestApproval
                {
                    Nomor = permit.Nomor,
                    ReqId = permit.ReqId,
                    WorkflowId = wf!.Id,
                    RequestStatus = StatusApproval.CANCELED,
                    Module = Module.GetName(Module.PERMIT),
                    EmployeeId = permit.Nik,
                    LevelApproval = wf.Level ?? 0,
                    IsCurrentDocument = true,
                    ActionBy = dto.CreatedBy,
                    ActionTime = DateTime.Now,
                    ActionByName = dto.CreatedName,
                    ReqTime = DateTime.Now,
                    StatusApproval = StatusApproval.CANCELED,
                    CreatedCompanyId = permit.CreatedCompanyId,
                    CreatedDepartmentId = permit.CreatedDepartmentId,
                };

                _dbcontext.RequestApprovals.Add(result);
                await _dbcontext.SaveChangesAsync();
                // ======================================= //

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "Success",
                    Data = permit,
                    IsError = false
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message,  Status = StatusCodes.Status400BadRequest, IsError = true});
                throw;
            }
        }

        [Authorize]
        [HttpPost("count")]
        public async Task<IActionResult> Count([FromBody] ParameterRequest parameter)
        {
            try
            {
                int year = DateTime.Now.Year;
                var waiting = await _dbcontext.RequestApprovals.Where(o => o.RequestStatus == StatusApproval.WAITING 
                    && o.CreatedCompanyId == parameter.CreatedCompanyId
                    && o.ReqTime.HasValue && o.ReqTime.Value.Year == year 
                    && o.IsCurrentDocument == true).ToListAsync();
                if (parameter.RoleId != 2)
                {
                    waiting = waiting.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }
                int countWaiting = waiting == null ? 0 : waiting.Count();
                
                var draft = await _dbcontext.RequestApprovals.Where(o => o.RequestStatus == StatusApproval.DRAFT 
                    && o.CreatedCompanyId == parameter.CreatedCompanyId
                    && o.ReqTime.HasValue && o.ReqTime.Value.Year == year
                    && o.IsCurrentDocument == true).ToListAsync();
                if (parameter.RoleId != 2)
                {
                    draft = draft.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }
                int countDraft = draft == null ? 0 : draft.Count();

                var readyToPrint = await _dbcontext.RequestApprovals.Where(o => o.RequestStatus == StatusApproval.READY_TO_PRINT 
                    && o.CreatedCompanyId == parameter.CreatedCompanyId
                    && o.ReqTime.HasValue && o.ReqTime.Value.Year == year
                    && o.IsCurrentDocument == true).ToListAsync();
                if (parameter.RoleId != 2)
                {
                    readyToPrint = readyToPrint.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }
                int countReadyToPrint = readyToPrint == null ? 0 : readyToPrint.Count();
                
                var printed = await _dbcontext.RequestApprovals.Where(o => o.RequestStatus == StatusApproval.PRINTED 
                    && o.CreatedCompanyId == parameter.CreatedCompanyId 
                    && o.IsCurrentDocument == true).ToListAsync();
                if (parameter.RoleId != 2)
                {
                    printed = printed.Where(o => o.CreatedDepartmentId == parameter.CreatedDepartmentId).ToList();
                }
                int countPrinted = printed == null ? 0 : printed.Count();

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "success",
                    Data = new CountDTO {    

                        TotalWaiting = countWaiting, 
                        TotalDraft = countDraft,
                        TotalReadyToPrint = countReadyToPrint, 
                        TotalPrinted = countPrinted,
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Status = StatusCodes.Status400BadRequest, IsError = true });
                throw;
            }
        }
    }
}
