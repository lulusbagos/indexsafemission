using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using CoreApp.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimperController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;
        private readonly ILogger<SimperController> _logger;

        public SimperController(AppDbContext context, IConfiguration configuration, ILogger<SimperController> logger)
        {
            _dbcontext = context;
            _config = configuration;
            _logger = logger;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Simper>>> Gets()
        {
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = await _dbcontext.Simpers.ToListAsync() });
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Simper>>> Gets([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return BadRequest("Page number and page size must be greater than 0.");
            }

            var totalSimper = await _dbcontext.Simpers.CountAsync();
            var simpers = await _dbcontext.Simpers
                .Skip((pageNumber - 1) * pageSize) 
                .Take(pageSize) 
                .ToListAsync();

            var response = new
            {
                TotalLocation = totalSimper,
                TotalPages = (int)Math.Ceiling(totalSimper / (double)pageSize),
                CurrentPage = pageNumber,
                PageSize = pageSize,
                Data = simpers
            };

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Simper>> Get(long id)
        {
            var simper = await _dbcontext.Simpers.FindAsync(id);

            if (simper == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = simper });
        }

        [HttpGet("file/bySimper/{simperId}/{documentName}")]
        public async Task<IActionResult> GetFileBySimper(long simperId, string documentName)
        {
            try
            {
				var normalizedName = (documentName ?? string.Empty).Trim();
				if (string.IsNullOrEmpty(normalizedName))
				{
					return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Document name is required." });
				}
				
                // Cari data di database berdasarkan SimperId dan DocumentName
				var simperDoc = await _dbcontext.SimperDocs
					.FirstOrDefaultAsync(s => s.SimperId == simperId && s.DocumentName != null && EF.Functions.ILike(s.DocumentName, normalizedName));

                if (simperDoc == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Document not found." });
                }

                // Ambil FilePath dari database
                string fullFilePath = simperDoc.FilePath ?? string.Empty;

                // Pastikan hanya mengambil nama file tanpa akses path berbahaya
                string sanitizedFilename = Path.GetFileName(fullFilePath);

                // Pastikan file benar-benar ada
                if (!System.IO.File.Exists(fullFilePath))
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "File not found in storage." });
                }

                // Baca file secara async
                var fileBytes = await System.IO.File.ReadAllBytesAsync(fullFilePath);

                // Tentukan Content-Type berdasarkan ekstensi file
                var fileExtension = Path.GetExtension(sanitizedFilename).ToLowerInvariant();
                string contentType = fileExtension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".pdf" => "application/pdf",
                    ".doc" or ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".txt" => "text/plain",
                    _ => "application/octet-stream"
                };

                // Kembalikan file dengan nama yang sesuai
                return File(fileBytes, contentType, sanitizedFilename);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = StatusCodes.Status500InternalServerError, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SimperCreateDto request)
        {
            if (request == null)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Data pengajuan harus diisi." });
            }

            try
            {
                _logger.LogInformation("[SIMPER CREATE] Request received: {@Request}", request);

                var session = string.IsNullOrWhiteSpace(request.Session)
                    ? null
                    : JsonConvert.DeserializeObject<UserSession>(request.Session);

                if (session?.Users == null)
                {
                    _logger.LogWarning("[SIMPER CREATE] Invalid session");
                    return Unauthorized(new { Status = StatusCodes.Status401Unauthorized, Message = "Session tidak valid." });
                }

                // Status pengajuan selalu langsung ke WAITING (tanpa DRAFT)
                request.Status = StatusApproval.WAITING;

                var companyId = session.ActiveCompanyId ?? session.Users.CompanyId;
                var departmentId = session.ActiveDepartmentId ?? session.Users.DepartmentId;
                var createdBy = session.Users.EmployeeId ?? "SYSTEM";

                _logger.LogInformation("[SIMPER CREATE] Session data - CompanyId: {CompanyId}, DepartmentId: {DepartmentId}, CreatedBy: {CreatedBy}", 
                    companyId, departmentId, createdBy);

                // Validasi PermitId
                if (request.PermitId <= 0)
                {
                    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "PermitId tidak valid." });
                }

                // Validasi Units
                if (request.Units == null || !request.Units.Any())
                {
                    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Minimal satu unit kendaraan harus dipilih." });
                }

                var permitEntity = await _dbcontext.Permits.FirstOrDefaultAsync(p => p.Id == request.PermitId);
                if (permitEntity == null)
                {
                    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Data Mine Permit tidak ditemukan." });
                }

                if ((!request.Id.HasValue || request.Id.Value <= 0) && !string.IsNullOrWhiteSpace(permitEntity.Nik))
                {
                    var submissionDate = request.Tanggal ?? DateTime.UtcNow;
                    var minAllowedDate = submissionDate.AddMonths(-10);

                    var recentSubmissionDate = await (from s in _dbcontext.Simpers
                                                       join p in _dbcontext.Permits on s.PermitId equals p.Id
                                                       where p.Nik == permitEntity.Nik
                                                             && s.Tanggal.HasValue
                                                             && s.Tanggal >= minAllowedDate
                                                             && (s.Status == null || s.Status.ToUpper() != StatusApproval.DRAFT)
                                                       orderby s.Tanggal descending
                                                       select s.Tanggal).FirstOrDefaultAsync();

                    if (recentSubmissionDate.HasValue)
                    {
                        var allowedDate = recentSubmissionDate.Value.AddMonths(10);
                        if (allowedDate > submissionDate)
                        {
                            return BadRequest(new
                            {
                                Status = StatusCodes.Status400BadRequest,
                                Message = $"NIK {permitEntity.Nik} sudah memiliki pengajuan SIMPER pada {recentSubmissionDate.Value:dd MMM yyyy}. Pengajuan baru hanya dapat dilakukan setelah {allowedDate:dd MMM yyyy}."
                            });
                        }
                    }
                }

                using var tran = await _dbcontext.Database.BeginTransactionAsync();
                try
                {
                    Simper simper;
                    bool isUpdate = false;

                    // ✅ FIX: Check if this is an update (DRAFT → WAITING)
                    if (request.Id.HasValue && request.Id.Value > 0)
                    {
                        // UPDATE existing DRAFT
                        simper = await _dbcontext.Simpers.FindAsync(request.Id.Value);
                        
                        if (simper == null)
                        {
                            return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "SIMPER tidak ditemukan." });
                        }

                        if (simper.Status != StatusApproval.DRAFT && simper.Status != StatusApproval.REVISION)
                        {
                            return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = $"Tidak dapat mengubah SIMPER dengan status {simper.Status}." });
                        }

                        isUpdate = true;
                        _logger.LogInformation("[SIMPER CREATE] Updating existing SIMPER ID: {SimperId}, ReqId: {ReqId}", simper.Id, simper.ReqId);

                        // Update fields
                        simper.PermitId = request.PermitId;
                        simper.Tanggal = request.Tanggal ?? DateTime.UtcNow;
                        simper.Nomor = request.Nomor;
                        simper.NomorSim = request.NomorSim;  // ✅ NEW
                        simper.Status = request.Status ?? StatusApproval.WAITING;
                        simper.MasaBerlaku = request.MasaBerlaku;  // Masa berlaku SIM
                        simper.MasaBerlakuSio = request.MasaBerlakuSio;  // ✅ NEW
                        simper.Kacamata = request.Kacamata;
                        simper.JenisSimper = request.JenisSimper;
                        simper.UpdatedBy = createdBy;
                        simper.UpdatedAt = DateTime.UtcNow;

                        _dbcontext.Simpers.Update(simper);
                        await _dbcontext.SaveChangesAsync();
                        _logger.LogInformation("[SIMPER CREATE] SIMPER updated: {SimperId}", simper.Id);

                        // Delete old units
                        var oldUnits = await _dbcontext.SimperUnit.Where(u => u.SimperId == simper.Id).ToListAsync();
                        if (oldUnits.Any())
                        {
                            _dbcontext.SimperUnit.RemoveRange(oldUnits);
                            await _dbcontext.SaveChangesAsync();
                            _logger.LogInformation("[SIMPER CREATE] Removed {Count} old units", oldUnits.Count);
                        }
                    }
                    else
                    {
                        // CREATE new SIMPER
                        var reqId = await GenerateReqIdAsync(request.JenisSimper);
                        _logger.LogInformation("[SIMPER CREATE] Generated ReqId: {ReqId}", reqId);

                        simper = new Simper
                        {
                            PermitId = request.PermitId,
                            Tanggal = request.Tanggal ?? DateTime.UtcNow,
                            Nomor = request.Nomor,
                            NomorSim = request.NomorSim,  // ✅ NEW
                            Status = request.Status ?? StatusApproval.WAITING,
                            MasaBerlaku = request.MasaBerlaku,  // Masa berlaku SIM
                            MasaBerlakuSio = request.MasaBerlakuSio,  // ✅ NEW
                            Kacamata = request.Kacamata,
                            EmployeeId = createdBy,
                            CompanyId = companyId,
                            Departemen = session.Users.Department,
                            ReqId = reqId,
                            JenisSimper = request.JenisSimper,
                            RefId = 0,
                            CreatedBy = createdBy,
                            CreatedAt = DateTime.UtcNow
                        };

                        _dbcontext.Simpers.Add(simper);
                        await _dbcontext.SaveChangesAsync();
                        _logger.LogInformation("[SIMPER CREATE] Simper created with ID: {SimperId}", simper.Id);
                    }

                    // Add units (same for create and update)
                    var unitRecords = request.Units.Select(unit => new SimperUnit
                    {
                        SimperId = simper.Id,
                        ReqId = simper.ReqId,
                        Kendaraan = unit.Kendaraan,
                        jenis_simper = unit.JenisSimper,
                        Kewenangan = unit.Akses,
                        JamMin = unit.JamMin,
                        JamAktual = unit.JamAktual,
                        CreatedBy = createdBy,
                        CreatedAt = DateTime.UtcNow
                    });

                    await _dbcontext.SimperUnit.AddRangeAsync(unitRecords);
                    await _dbcontext.SaveChangesAsync();
                    _logger.LogInformation("[SIMPER CREATE] SimperUnit records saved: {Count}", request.Units.Count);

                    // Save documents if any
                    if (request.Documents != null && request.Documents.Any())
                    {
                        // Delete old documents if updating
                        if (isUpdate)
                        {
                            var oldDocs = await _dbcontext.SimperDocs.Where(d => d.SimperId == simper.Id).ToListAsync();
                            if (oldDocs.Any())
                            {
                                _dbcontext.SimperDocs.RemoveRange(oldDocs);
                                await _dbcontext.SaveChangesAsync();
                            }
                        }

                        var docRecords = request.Documents.Select(doc => new SimperDoc
                        {
                            SimperId = simper.Id,
                            FileType = doc.FileType,
                            DocumentName = doc.DocumentName,
                            Filename = doc.FileName,
                            FilePath = doc.FilePath,
                            CreatedBy = createdBy,
                            CreatedAt = DateTime.UtcNow
                        });

                        await _dbcontext.SimperDocs.AddRangeAsync(docRecords);
                        await _dbcontext.SaveChangesAsync();
                        _logger.LogInformation("[SIMPER CREATE] SimperDoc records saved: {Count}", request.Documents.Count);
                    }

                    // ✅ Handle RequestApproval for WAITING status
                    if (request.Status == StatusApproval.WAITING)
                    {
                        var activeRoleId = session.ActiveRoleId ?? session.Users.RoleId;
                        
                        _logger.LogInformation("[SIMPER CREATE] ========================================");
                        _logger.LogInformation("[SIMPER CREATE] WORKFLOW SEARCH START");
                        _logger.LogInformation("[SIMPER CREATE] RoleId: {RoleId}, CompanyId: {CompanyId}, DepartmentId: {DepartmentId}", 
                            activeRoleId, companyId, departmentId);

                        var allSimperWorkflows = await _dbcontext.Workflows
                            .Where(w => w.ModuleId == Module.SIMPER)
                            .Select(w => new { w.Id, w.WorkflowName, w.RoleId, w.Level, w.CompanyId, w.ModuleId, w.ModuleName })
                            .ToListAsync();
                        
                        _logger.LogInformation("[SIMPER CREATE] Available SIMPER workflows in database: {@Workflows}", allSimperWorkflows);

                        var workflow = await _dbcontext.Workflows
                            .Where(w => w.RoleId == activeRoleId && w.ModuleId == Module.SIMPER)
                            .OrderBy(w => w.Level)
                            .FirstOrDefaultAsync();

                        if (workflow == null)
                        {
                            _logger.LogWarning("[SIMPER CREATE] No workflow found for RoleId {RoleId}, trying without role filter...", 
                                activeRoleId);
                            
                            workflow = await _dbcontext.Workflows
                                .Where(w => w.ModuleId == Module.SIMPER && w.Level == 1)
                                .OrderBy(w => w.Id)
                                .FirstOrDefaultAsync();
                                
                            if (workflow != null)
                            {
                                _logger.LogWarning("[SIMPER CREATE] Using fallback workflow: {WorkflowId} - {WorkflowName} (RoleId: {RoleId})", 
                                    workflow.Id, workflow.WorkflowName, workflow.RoleId);
                            }
                        }

                        if (workflow == null)
                        {
                            _logger.LogError("[SIMPER CREATE] ========================================");
                            _logger.LogError("[SIMPER CREATE] WORKFLOW NOT FOUND - CRITICAL ERROR");
                            _logger.LogError("[SIMPER CREATE] User RoleId: {RoleId}", activeRoleId);
                            _logger.LogError("[SIMPER CREATE] Module: {Module}", Module.SIMPER);
                            _logger.LogError("[SIMPER CREATE] Available workflows: {@Workflows}", allSimperWorkflows);
                            _logger.LogError("[SIMPER CREATE] ========================================");
                            
                            await tran.RollbackAsync();
                            return BadRequest(new { 
                                Status = StatusCodes.Status400BadRequest, 
                                Message = $"Workflow tidak ditemukan untuk module SIMPER dengan Role ID {activeRoleId}. " +
                                         $"Database memiliki {allSimperWorkflows.Count} workflow SIMPER. " +
                                         $"Silakan hubungi administrator untuk setup workflow untuk role Anda." 
                            });
                        }

                        _logger.LogInformation("[SIMPER CREATE] ✅ Workflow found successfully!");
                        _logger.LogInformation("[SIMPER CREATE] Workflow ID: {WorkflowId}", workflow.Id);
                        _logger.LogInformation("[SIMPER CREATE] Workflow Name: {WorkflowName}", workflow.WorkflowName);
                        _logger.LogInformation("[SIMPER CREATE] Role ID: {RoleId}", workflow.RoleId);
                        _logger.LogInformation("[SIMPER CREATE] Level: {Level}", workflow.Level);
                        _logger.LogInformation("[SIMPER CREATE] Company ID: {CompanyId}", workflow.CompanyId);
                        _logger.LogInformation("[SIMPER CREATE] ========================================");

                        var requestApproval = new RequestApproval
                        {
                            ReqId = simper.ReqId,
                            Nomor = request.Nomor,
                            ReqTime = DateTime.UtcNow,
                            Module = Module.GetName(Module.SIMPER),
                            WorkflowId = workflow.Id,
                            EmployeeId = createdBy,
                            LevelApproval = workflow.Level ?? 1,
                            RequestStatus = StatusApproval.WAITING,  // ✅ FIX: Changed from DRAFT to WAITING
                            StatusApproval = StatusApproval.WAITING,  // ✅ FIX: Changed from DRAFT to WAITING
                            ActionBy = createdBy,
                            ActionByName = session.Users.FullName,
                            ActionTime = DateTime.UtcNow,
                            CreatedCompanyId = companyId,
                            CreatedDepartmentId = departmentId,
                            ReqRoleId = session.ActiveRoleId ?? session.Users.RoleId,
                            IsCurrentDocument = true
                        };

                        await _dbcontext.RequestApprovals.AddAsync(requestApproval);
                        await _dbcontext.SaveChangesAsync();
                        _logger.LogInformation("[SIMPER CREATE] RequestApproval saved with status WAITING");
                    }

                    await tran.CommitAsync();
                    
                    return Ok(new 
                    { 
                        Status = StatusCodes.Status201Created, 
                        Message = "Pengajuan Simper berhasil disimpan.", 
                        Data = simper.Id.ToString(), 
                        ReqId = simper.ReqId 
                    });
                }
                catch (DbUpdateException dbEx)
                {
                    await tran.RollbackAsync();
                    _logger.LogError(dbEx, "[SIMPER CREATE] Database update error: {Message}", dbEx.InnerException?.Message ?? dbEx.Message);
                    return BadRequest(new 
                    { 
                        Status = StatusCodes.Status400BadRequest, 
                        Message = "An error occurred while saving the entity changes. See the inner exception for details.",
                        Detail = dbEx.InnerException?.Message ?? dbEx.Message
                    });
                }
                catch (Exception ex)
                {
                    await tran.RollbackAsync();
                    _logger.LogError(ex, "[SIMPER CREATE] Error: {Message}", ex.Message);
                    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SIMPER CREATE] Outer exception: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new 
                { 
                    Status = StatusCodes.Status500InternalServerError, 
                    Message = "Internal server error", 
                    Detail = ex.Message 
                });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Simper request)
        {
            var simper = await _dbcontext.Simpers.FindAsync(id);
            if (simper == null)
            {
                return NotFound();
            }

            simper.Tanggal = request.Tanggal;
            simper.Nomor = request.Nomor;
            simper.Status = request.Status;
            simper.EmployeeId = request.EmployeeId;
            simper.CompanyId = request.CompanyId;
            simper.Kacamata = request.Kacamata;
            simper.MasaBerlaku = request.MasaBerlaku;
            simper.PermitId = request.PermitId;
            simper.Departemen = request.Departemen;
            simper.UpdatedBy = request.UpdatedBy;
            simper.UpdatedAt = DateTime.UtcNow;

            _dbcontext.Entry(simper).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = simper });
        }

        [HttpDelete("simper/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var simper = await _dbcontext.Simpers.FirstOrDefaultAsync(s => s.Id == id);
            if (simper == null)
            {
                return NotFound();
            }

            _dbcontext.Simpers.Remove(simper);
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = simper });
        }



        [Authorize]
        [HttpDelete("simper-unit/{id}")]
        public async Task<IActionResult> DeleteUnit(long id)
        {
            var simperUnits = await _dbcontext.SimperUnit.Where(s => s.SimperId == id).ToListAsync();
            if (simperUnits.Any())
            {
                _dbcontext.SimperUnit.RemoveRange(simperUnits);
                await _dbcontext.SaveChangesAsync();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = simperUnits });
        }

        private async Task<string> GenerateReqIdAsync(string jenisSimper)
        {
            var module = Module.SIMPER;
            var tipe = string.IsNullOrEmpty(jenisSimper)
                ? TipePengajuan.BARU
                : TipePengajuan.GetValue(jenisSimper.ToUpper());

            if (tipe == "Unknown")
            {
                tipe = TipePengajuan.BARU;
            }

            var year = DateTime.Now.Year.ToString().Substring(2);
            var month = DateTime.Now.Month.ToString("D2");
            var prefix = $"{module}{tipe}{year}{month}";

            var lastReqId = await _dbcontext.Simpers
                .Where(s => s.ReqId != null && s.ReqId.StartsWith(prefix))
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => s.ReqId)
                .FirstOrDefaultAsync();

            var nextSuffix = "0001";
            if (!string.IsNullOrEmpty(lastReqId) && lastReqId.Length >= prefix.Length + 4)
            {
                var lastNumber = lastReqId[^4..];
                if (int.TryParse(lastNumber, out var numeric))
                {
                    nextSuffix = (numeric + 1).ToString("D4");
                }
            }

            return $"{prefix}{nextSuffix}";
        }



        [Authorize]
        [HttpGet("simper-karyawan")]
        public async Task<ActionResult> GetSimperWithPermit([FromQuery] PagingData pagingData)
        {
            try
            {
                var result = await (from simper in _dbcontext.Simpers
                                    join permit in _dbcontext.Permits
                                    on simper.PermitId equals permit.Id into permitGroup
                                    from permit in permitGroup.DefaultIfEmpty()
                                    where simper.Departemen == pagingData.Department
                                    select new SimperJoin
                                    {
                                        Id = simper.Id,  // Now matches long type
                                        Nomor = simper.Nomor,
                                        Tanggal = simper.Tanggal,
                                        Nik = permit.Nik,
                                        Status = simper.Status,
                                        Perusahaan = permit.Perusahaan,
                                        Departemen = permit.Departemen,
                                        Nama = permit.Nama,
                                        PermitId = permit.Id,
                                    }).ToListAsync();

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                // Logging error untuk mengetahui field mana yang bermasalah
                var errorMessage = $"Error: {ex.Message} \n StackTrace: {ex.StackTrace}";
                Console.WriteLine(errorMessage); // Bisa diganti dengan logger seperti Serilog atau NLog

                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Error occurred", ErrorDetail = ex.Message });
            }
        }


        [Authorize]
        [HttpGet("simper-unit/{id}")]
        public async Task<ActionResult> GetSimperUnit(long id)
        {
            var simper = await _dbcontext.Simpers
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (simper == null)
            {
                return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "SIMPER tidak ditemukan." });
            }

            var units = await _dbcontext.SimperUnit
                .AsNoTracking()
                .Where(su => su.SimperId == id)
                .Select(su => new
                {
                    su.Id,
                    su.Kendaraan,
                    JenisSimper = su.jenis_simper,
                    su.Kewenangan,
                    su.JamMin,
                    su.JamAktual
                })
                .ToListAsync();

            var kendaraanLabel = string.Join(", ", units.Select(u => u.Kendaraan).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct());
            var aksesLabel = string.Join(", ", units.Select(u => u.Kewenangan).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct());

            var payload = new[]
            {
                new
                {
                    simper.Id,
                    simper.PermitId,
                    simper.Tanggal,
                    simper.Nomor,
                    simper.NomorSim,
                    simper.Status,
                    simper.MasaBerlaku,
                    simper.MasaBerlakuSio,
                    simper.Kacamata,
                    simper.EmployeeId,
                    simper.RefId,
                    simper.ReqId,
                    simper.CompanyId,
                    simper.Departemen,
                    simper.JenisSimper,
                    Kendaraan = kendaraanLabel,
                    Akses = aksesLabel,
                    JamMin = units.FirstOrDefault()?.JamMin,
                    JamAktual = units.FirstOrDefault()?.JamAktual,
                    Units = units
                }
            };

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = payload });
        }

        [Authorize]
        [HttpGet("pengajuan")]
        public async Task<IActionResult> GetPengajuan([FromQuery] PagingData pagingData)
        {
            var session = string.IsNullOrWhiteSpace(pagingData.Session)
                ? null
                : JsonConvert.DeserializeObject<UserSession>(pagingData.Session);
            var companyId = pagingData.CreatedCompanyId ?? session?.ActiveCompanyId ?? session?.Users?.CompanyId;
            var departmentId = pagingData.CreatedDepartmentId ?? session?.ActiveDepartmentId ?? session?.Users?.DepartmentId;

            var query = _dbcontext.VwPengajuanSimpers.AsQueryable();
            if (companyId.HasValue)
            {
                query = query.Where(x => x.CompanyId == companyId.Value);
            }
            if (!string.IsNullOrEmpty(pagingData.Department))
            {
                query = query.Where(x => x.Departemen == pagingData.Department);
            }

            var items = await query
                .OrderByDescending(x => x.Tanggal)
                .Take(pagingData.PageSize > 0 ? pagingData.PageSize : 50)
                .ToListAsync();

            var reqIds = items
                .Select(x => x.ReqId)
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .ToList();

            var timelineRecords = await (from ra in _dbcontext.RequestApprovals
                                         join wf in _dbcontext.Workflows on ra.WorkflowId equals wf.Id into wfGroup
                                         from wf in wfGroup.DefaultIfEmpty()
                                         where reqIds.Contains(ra.ReqId)
                                         orderby ra.LevelApproval
                                         select new SimperTimelineDto
                                         {
                                             ReqId = ra.ReqId,
                                             Level = ra.LevelApproval,
                                             Status = ra.StatusApproval ?? ra.RequestStatus,
                                             ActionBy = ra.ActionBy,
                                             ActionByName = ra.ActionByName,
                                             ActionTime = ra.ActionTime,
                                             Notes = ra.Notes,
                                             WorkflowName = wf.WorkflowName
                                         }).ToListAsync();

            var timelineLookup = timelineRecords
                .GroupBy(t => t.ReqId ?? string.Empty)
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = items.Select(item =>
            {
                var dto = new PengajuanSimperDto
                {
                    Id = item.Id,
                    ReqId = item.ReqId,
                    PermitId = item.PermitId,
                    Nomor = item.Nomor,
                    Tanggal = item.Tanggal,
                    Status = item.Status,
                    JenisSimper = item.JenisSimper,
                    Departemen = item.Departemen,
                    Kendaraan = item.Kendaraan,
                    Akses = item.Akses,
                    CurrentLevel = item.CurrentLevel,
                    CurrentStatus = item.CurrentStatus,
                    IsRejected = item.IsRejected,
                    LastActionBy = item.LastActionBy,
                    LastActionByName = item.LastActionByName,
                    LastActionTime = item.LastActionTime,
                    LastActionNotes = item.LastActionNotes,
                    WorkflowName = item.WorkflowName,
                    NotificationTime = item.NotificationTime,
                    NotificationTitle = item.NotificationTitle,
                    NotificationDescription = item.NotificationDescription,
                    Timeline = timelineLookup.TryGetValue(item.ReqId ?? string.Empty, out var list) ? list : new List<SimperTimelineDto>()
                };
                return dto;
            }).ToList();

            var summary = new
            {
                total = result.Count,
                pending = result.Count(r => string.Equals(r.CurrentStatus, "pending", StringComparison.OrdinalIgnoreCase)),
                approved = result.Count(r => string.Equals(r.CurrentStatus, "approved", StringComparison.OrdinalIgnoreCase)),
                rejected = result.Count(r => r.IsRejected == true)
            };

            return Ok(new
            {
                Status = StatusCodes.Status200OK,
                Message = "Success",
                Summary = summary,
                Data = result
            });
        }

        [Authorize]
        [HttpGet("my-submissions")]
        public async Task<IActionResult> GetMySubmissions([FromQuery] string? session)
        {
            try
            {
                var userSession = string.IsNullOrWhiteSpace(session)
                    ? null
                    : JsonConvert.DeserializeObject<UserSession>(session);

                if (userSession?.Users == null)
                {
                    return Unauthorized(new { Status = StatusCodes.Status401Unauthorized, Message = "Session tidak valid." });
                }

                var employeeId = userSession.Users.EmployeeId;
                var companyId = userSession.ActiveCompanyId ?? userSession.Users.CompanyId;
                var department = userSession.Users.Department;

                // Get all SIMPER submissions by this employee including DRAFT
                var query = from s in _dbcontext.Simpers
                            join p in _dbcontext.Permits on s.PermitId equals p.Id
                            join su in _dbcontext.SimperUnit on s.Id equals su.SimperId into unitGroup
                            from su in unitGroup.DefaultIfEmpty()
                            where s.EmployeeId == employeeId
                            select new
                            {
                                Id = s.Id,
                                ReqId = s.ReqId,
                                PermitId = s.PermitId,
                                Nomor = s.Nomor,
                                Tanggal = s.Tanggal,
                                Status = s.Status,
                                JenisSimper = s.JenisSimper,
                                MasaBerlaku = s.MasaBerlaku,
                                Kacamata = s.Kacamata,
                                EmployeeId = s.EmployeeId,
                                CompanyId = s.CompanyId,
                                Departemen = s.Departemen,
                                Nik = p.Nik,
                                Nama = p.Nama,
                                Perusahaan = p.Perusahaan,
                                Kendaraan = su != null ? su.Kendaraan : null,
                                Akses = su != null ? su.Kewenangan : null,
                                CreatedAt = s.CreatedAt,
                                CreatedBy = s.CreatedBy
                            };

                var items = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync();

                // Get timeline for items that have ReqId
                var reqIds = items
                    .Where(x => !string.IsNullOrEmpty(x.ReqId))
                    .Select(x => x.ReqId)
                    .Distinct()
                    .ToList();

                var timelineRecords = new List<SimperTimelineDto>();
                if (reqIds.Any())
                {
                    timelineRecords = await (from ra in _dbcontext.RequestApprovals
                                             join wf in _dbcontext.Workflows on ra.WorkflowId equals wf.Id into wfGroup
                                             from wf in wfGroup.DefaultIfEmpty()
                                             where reqIds.Contains(ra.ReqId)
                                             orderby ra.LevelApproval
                                             select new SimperTimelineDto
                                             {
                                                 ReqId = ra.ReqId,
                                                 Level = ra.LevelApproval,
                                                 Status = ra.StatusApproval ?? ra.RequestStatus,
                                                 ActionBy = ra.ActionBy,
                                                 ActionByName = ra.ActionByName,
                                                 ActionTime = ra.ActionTime,
                                                 Notes = ra.Notes,
                                                 WorkflowName = wf.WorkflowName
                                             }).ToListAsync();
                }

                var timelineLookup = timelineRecords
                    .GroupBy(t => t.ReqId ?? string.Empty)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var result = items.Select(item => new
                {
                    Id = item.Id,
                    ReqId = item.ReqId,
                    PermitId = item.PermitId,
                    Nomor = item.Nomor,
                    Tanggal = item.Tanggal,
                    Status = item.Status,
                    JenisSimper = item.JenisSimper,
                    MasaBerlaku = item.MasaBerlaku,
                    Kacamata = item.Kacamata,
                    EmployeeId = item.EmployeeId,
                    Nik = item.Nik,
                    Nama = item.Nama,
                    Perusahaan = item.Perusahaan,
                    Departemen = item.Departemen,
                    Kendaraan = item.Kendaraan,
                    Akses = item.Akses,
                    CurrentStatus = item.Status,
                    Timeline = timelineLookup.TryGetValue(item.ReqId ?? string.Empty, out var list) ? list : new List<SimperTimelineDto>()
                }).ToList();

                var summary = new
                {
                    total = result.Count,
                    draft = result.Count(r => string.Equals(r.Status, "DRAFT", StringComparison.OrdinalIgnoreCase)),
                    waiting = result.Count(r => string.Equals(r.Status, "WAITING", StringComparison.OrdinalIgnoreCase) || 
                                                string.Equals(r.Status, "PENDING", StringComparison.OrdinalIgnoreCase)),
                    approved = result.Count(r => string.Equals(r.Status, "APPROVED", StringComparison.OrdinalIgnoreCase)),
                    rejected = result.Count(r => string.Equals(r.Status, "REJECTED", StringComparison.OrdinalIgnoreCase))
                };

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "Success",
                    Summary = summary,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[MY SUBMISSIONS] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("documents/{simperId}")]
        public async Task<IActionResult> GetDocuments(long simperId)
        {
            if (simperId <= 0)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "SimperId tidak valid." });
            }

            var documents = await _dbcontext.SimperDocs
                .AsNoTracking()
                .Where(d => d.SimperId == simperId && d.DeletedAt == null)
                .OrderByDescending(d => d.CreatedAt)
                .Select(d => new
                {
                    d.Id,
                    d.SimperId,
                    d.DocumentName,
                    d.Filename,
                    d.FileType,
                    d.FilePath,
                    d.CreatedAt,
                    d.CreatedBy
                })
                .ToListAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = documents });
        }
    }
    }
