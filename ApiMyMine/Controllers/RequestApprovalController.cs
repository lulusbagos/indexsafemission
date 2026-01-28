using AutoMapper.Configuration.Annotations;
using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using CoreApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestApprovalController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        //private readonly HanomanDbContext _oneDbContext;
        private readonly OneDbContext _oneDbContext;
        private readonly FtpService _ftpService;
        private IConfiguration _config;

        public RequestApprovalController(AppDbContext appDbContext, OneDbContext context, IConfiguration configuration)
        {
            _dbcontext = appDbContext;
            _oneDbContext = context;
            _config = configuration;
            _ftpService = new FtpService(configuration);
        }

        [HttpGet]
        [Authorize]
        public IActionResult Gets()
        {
            try
            {
                var result = _dbcontext.RequestApprovals.ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/reqid/{reqId}")]
        public async Task<IActionResult> GetsByReqId(string reqId)
        {
            try
            {
                var response = new ResponseData<List<RequestApprovalDto>>();
                IQueryable<RequestApprovalDto> query;
                // Mulai query
                IQueryable<RequestApproval> requestApprovals = _dbcontext.RequestApprovals.Where(o => o.ReqId == reqId);
                if(requestApprovals.ToList().Count == 0)
                {
                    return NotFound();
                }
                if (requestApprovals.FirstOrDefault()!.Module == "PERMIT")
                {
                    query = from ra in requestApprovals
                            join p in _dbcontext.Permits on ra.EmployeeId equals p.Nik
                            join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                            join r in _dbcontext.Roles on w.RoleId equals r.Id
                            where p.ReqId == reqId
                            orderby ra.Id
                            select new RequestApprovalDto
                            {
                                RequestApprovalId = ra.Id,
                                Nomor = ra.Nomor,
                                ReqId = ra.ReqId,
                                ReqTime = ra.ReqTime,
                                Module = ra.Module,
                                EmployeeId = ra.EmployeeId,
                                RequestStatus = ra.RequestStatus,
                                Notes = ra.Notes,
                                WorkflowId = ra.WorkflowId,
                                WorkflowName = w.WorkflowName,
                                RoleId = w.RoleId,
                                RoleName = r.RoleName,
                                Perusahaan = p.Perusahaan,
                                Jabatan = p.Jabatan,
                                Posisi = p.Posisi,
                                Nama = p.Nama,
                                DocId = p.Id,
                                Tanggal = p.Tanggal,
                                Status = p.Status,
                                Pengajuan = p.Pengajuan,
                                TipePengajuan = p.TipePengajuan,
                                Nik = p.Nik,
                                Departemen = p.Departemen,
                                ActionBy = ra.ActionBy,
                                ActionByName = ra.ActionByName,
                                ActionTime = ra.ActionTime,
                            };
                } else if (requestApprovals.FirstOrDefault()!.Module == "COMMISSIONING")
                {
                    query = from ra in requestApprovals
                            join c in _dbcontext.Commissionings on ra.ReqId equals c.ReqId
                            join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                            join r in _dbcontext.Roles on w.RoleId equals r.Id
                            where c.ReqId == reqId
                            orderby ra.Id
                            select new RequestApprovalDto
                            {
                                RequestApprovalId = ra.Id,
                                Nomor = ra.Nomor,
                                ReqId = ra.ReqId,
                                ReqTime = ra.ReqTime,
                                Module = ra.Module,
                                EmployeeId = ra.EmployeeId,
                                RequestStatus = ra.RequestStatus,
                                Notes = ra.Notes,
                                WorkflowId = ra.WorkflowId,
                                WorkflowName = w.WorkflowName,
                                RoleId = w.RoleId,
                                RoleName = r.RoleName,
                                Perusahaan = c.EquipmentCompanyName,
                                Departemen = c.EquipmentDepartment,
                                //Jabatan = p.Jabatan,
                                //Posisi = p.Posisi,
                                Nik = c.CreatedBy,
                                Nama = c.CreatedName,
                                DocIdString = c.Id,
                                Tanggal = c.SubmitionDate,
                                Status = c.Status,
                                Pengajuan = Module.GetName(Module.COMMISSIONING),
                                TipePengajuan = c.SubmissionType,                                
                                ActionBy = ra.ActionBy,
                                ActionByName = ra.ActionByName,
                                ActionTime = ra.ActionTime,
                            };
                }
                else
                {
                    query = from ra in requestApprovals
                            join c in _dbcontext.SpecialPermits on ra.ReqId equals c.ReqId
                            join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                            join r in _dbcontext.Roles on w.RoleId equals r.Id
                            where c.ReqId == reqId
                            orderby ra.Id
                            select new RequestApprovalDto
                            {
                                RequestApprovalId = ra.Id,
                                Nomor = ra.Nomor,
                                ReqId = ra.ReqId,
                                ReqTime = ra.ReqTime,
                                Module = ra.Module,
                                EmployeeId = ra.EmployeeId,
                                RequestStatus = ra.RequestStatus,
                                Notes = ra.Notes,
                                WorkflowId = ra.WorkflowId,
                                WorkflowName = w.WorkflowName,
                                RoleId = w.RoleId,
                                RoleName = r.RoleName,
                                Perusahaan = c.ImplementingContractor,
                                Departemen = c.Department,
                                //Jabatan = p.Jabatan,
                                //Posisi = p.Posisi,
                                Nik = c.CreatedBy,
                                Nama = c.NameWhoAllowed,
                                DocIdString = c.Id,
                                Tanggal = c.IssueDate,
                                Status = c.Status,
                                Pengajuan = Module.GetName(Module.COMMISSIONING),
                                TipePengajuan = c.ActivityType,
                                ActionBy = ra.ActionBy,
                                ActionByName = ra.ActionByName,
                                ActionTime = ra.ActionTime,
                            };
                }

                // Hitung total data sebelum paging
                var totalRecords = await query.CountAsync();

                // Terapkan paging: Skip dan Take
                var pagedResult = await query
                    .OrderBy(x => x.RequestApprovalId)
                    .ToListAsync();

                response = new ResponseData<List<RequestApprovalDto>>
                {
                    Status = StatusCodes.Status200OK,
                    Message = "",
                    Data = pagedResult,
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<RequestApprovalDto>>> Gets([FromQuery] PagingData pagingData)
        {
            try
            {
                var response = new ResponsePaging<List<RequestApprovalDto>>();
                var session = JsonConvert.DeserializeObject<Users>(pagingData!.Session!);
                var sessionModule = (from ur in _dbcontext.UserRoles
                                     join w in _dbcontext.Workflows on ur.RoleId equals w.RoleId
                                     where ur.UserId == session!.Id &&  ur.RoleId == pagingData.RoleId
                                     select new
                                     {
                                         RoleId = ur.Id,
                                         ModuleName = w.ModuleName,
                                         WorkflowName = w.WorkflowName,
                                         IsByDepartment = w.IsByDepartment,
                                         IsApproveIc = w.IsApproveIc,
                                         CompanyId = w.CompanyId,
                                     }).ToList();

                
                List<RequestApprovalDto> queryPermit = new List<RequestApprovalDto>();
                List<RequestApprovalDto> querySimper = new List<RequestApprovalDto>();
                List<RequestApprovalDto> queryCommissioning = new List<RequestApprovalDto>();
                List<RequestApprovalDto> querySpecialPermit = new List<RequestApprovalDto>();
                // jika ingin menampilkan dokumen reject pada menu request approval
                /*if (pagingData.RoleId == 2)  // jika login role ADMIN PERMIT (2) dan level 1 dan REJECTED
                {
                    queryPermit = await (from ra in _dbcontext.RequestApprovals
                                         join p in _dbcontext.Permits on ra.ReqId equals p.ReqId
                                         join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                                         where ra.LevelApproval == 1 // hny hanya level 1
                                         && ra.RequestStatus == StatusApproval.REJECTED
                                         //&& p.Status != "CLOSED"
                                         && p.Status != "PRINTED"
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
                                             WorkflowId = ra.WorkflowId,
                                             WorkflowName = w.WorkflowName,
                                             RoleId = w.RoleId,
                                             RoleName = pagingData.RoleName, // r.RoleName,
                                             Perusahaan = p.Perusahaan,
                                             Nama = p.Nama,
                                             DocId = p.Id,
                                             DocIdString = "",
                                             Tanggal = p.Tanggal,
                                             Status = p.Status,
                                             Pengajuan = p.Pengajuan,
                                             TipePengajuan = p.TipePengajuan,
                                             Nik = p.Nik,
                                             Departemen = p.Departemen,
                                             IsByDepartment = w.IsByDepartment,
                                             Level = ra.LevelApproval,
                                         }).ToListAsync();

                    querySimper = await (from ra in _dbcontext.RequestApprovals
                                         join su in _dbcontext.SimperUnit on ra.ReqId equals su.ReqId
                                         join s in _dbcontext.Simpers on su.SimperId equals s.Id
                                         join p in _dbcontext.Permits on s.PermitId equals p.Id
                                         join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                                         where ra.LevelApproval == 1  // hanya level 1
                                         && ra.RequestStatus == StatusApproval.REJECTED
                                         //&& s.Status != "CLOSED"
                                         && s.Status != "PRINTED"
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
                                             WorkflowId = ra.WorkflowId,
                                             WorkflowName = "", // w.WorkflowName,
                                             RoleId = 0, // w.RoleId,
                                             RoleName = "", // r.RoleName,
                                             Perusahaan = p.Perusahaan,
                                             Nama = p.Nama,
                                             DocId = p.Id,
                                             DocIdString = s.Id,
                                             Tanggal = p.Tanggal,
                                             Status = s.Status,
                                             Pengajuan = "SIMPER",
                                             TipePengajuan = su.jenis_simper,
                                             Nik = p.Nik,
                                             Departemen = p.Departemen,
                                             IsByDepartment = w.IsByDepartment,
                                             Level = ra.LevelApproval,
                                         }).ToListAsync();
                } else
                {
                    queryPermit = await (from ra in _dbcontext.RequestApprovals
                                         join p in _dbcontext.Permits on ra.ReqId equals p.ReqId
                                         join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                                         join r in _dbcontext.Roles on w.RoleId equals r.Id
                                         where ra.ReqRoleId == pagingData.RoleId
                                         && p.Status != "CLOSED"
                                         && p.Status != "PRINTED"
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
                                             WorkflowId = ra.WorkflowId,
                                             WorkflowName = w.WorkflowName,
                                             RoleId = w.RoleId,
                                             RoleName = r.RoleName,
                                             Perusahaan = p.Perusahaan,
                                             Nama = p.Nama,
                                             DocId = p.Id,
                                             DocIdString = "",
                                             Tanggal = p.Tanggal,
                                             Status = p.Status,
                                             Pengajuan = p.Pengajuan,
                                             TipePengajuan = p.TipePengajuan,
                                             Nik = p.Nik,
                                             Departemen = p.Departemen,
                                             IsByDepartment = w.IsByDepartment,
                                             Level = ra.LevelApproval,
                                         }).ToListAsync();

                    querySimper = await (from ra in _dbcontext.RequestApprovals
                                         join su in _dbcontext.SimperUnit on ra.ReqId equals su.ReqId
                                         join s in _dbcontext.Simpers on su.SimperId equals s.Id
                                         join p in _dbcontext.Permits on s.PermitId equals p.Id
                                         join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                                         join r in _dbcontext.Roles on w.RoleId equals r.Id
                                         where ra.ReqRoleId == pagingData.RoleId
                                         && s.Status != "CLOSED"
                                         && s.Status != "PRINTED"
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
                                             WorkflowId = ra.WorkflowId,
                                             WorkflowName = "", // w.WorkflowName,
                                             RoleId = 0, // w.RoleId,
                                             RoleName = "", // r.RoleName,
                                             Perusahaan = p.Perusahaan,
                                             Nama = p.Nama,
                                             DocId = p.Id,
                                             DocIdString = s.Id,
                                             Tanggal = p.Tanggal,
                                             Status = s.Status,
                                             Pengajuan = "SIMPER",
                                             TipePengajuan = su.jenis_simper,
                                             Nik = p.Nik,
                                             Departemen = p.Departemen,
                                             IsByDepartment = w.IsByDepartment,
                                             Level = ra.LevelApproval,
                                         }).ToListAsync();
                }*/
                queryPermit = await (from ra in _dbcontext.RequestApprovals
                                     join p in _dbcontext.Permits on ra.ReqId equals p.ReqId into gjP
                                     from p in gjP.DefaultIfEmpty()
                                     join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id into gjW
                                     from w in gjW.DefaultIfEmpty()
                                     join r in _dbcontext.Roles on w.RoleId equals r.Id into gjR
                                     from r in gjR.DefaultIfEmpty()
                                     where ra.ReqRoleId == pagingData.RoleId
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
                                     }).Where(o => o.Pengajuan != null).ToListAsync();

                IQueryable<RequestApproval> requestApprovals = _dbcontext.RequestApprovals.Where(o => o.IsCurrentDocument == true && o.ReqRoleId == pagingData.RoleId);
                querySimper = await (from ra in requestApprovals
                                     join su in _dbcontext.SimperUnit on ra.ReqId equals su.ReqId
                                     join s in _dbcontext.Simpers on su.SimperId equals s.Id
                                     join p in _dbcontext.Permits on s.PermitId equals p.Id
                                     join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                                     join r in _dbcontext.Roles on w.RoleId equals r.Id
                                     where ra.ReqRoleId == pagingData.RoleId
                                     && s.Status != "CLOSED"
                                     && s.Status != "PRINTED"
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
                                         WorkflowName = "", // w.WorkflowName,
                                         RoleId = 0, // w.RoleId,
                                         RoleName = "", // r.RoleName,
                                         Perusahaan = p.Perusahaan,
                                         Nama = p.Nama,
                                         DocId = p.Id,
										 DocIdString = s.Id.ToString(),  // Convert long to string
										 Tanggal = p.Tanggal,
                                         Status = s.Status,
                                         Pengajuan = "SIMPER",
                                         TipePengajuan = su.jenis_simper,
                                         Nik = p.Nik,
                                         Departemen = p.Departemen,
                                         IsByDepartment = w.IsByDepartment,
                                         IsCurrentDocument = ra.IsCurrentDocument,
                                         Level = ra.LevelApproval,
                                     }).Where(o => o.Pengajuan != null).ToListAsync();

                IQueryable<RequestApproval> requestApprovals2 = _dbcontext.RequestApprovals.Where(o => o.IsCurrentDocument == true && o.ReqRoleId == pagingData.RoleId);
                queryCommissioning = await (from ra in requestApprovals2
                                            join c in _dbcontext.Commissionings on ra.ReqId equals c.ReqId
                                            join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id into workflowJoin
                                            from w in workflowJoin.DefaultIfEmpty() // LEFT JOIN workflows
                                            join r in _dbcontext.Roles on w.RoleId equals r.Id into roleJoin
                                            from r in roleJoin.DefaultIfEmpty() // LEFT JOIN roles
                                            where ra.ReqRoleId == pagingData.RoleId
                                    && c.Status != "CLOSED"
                                    //&& c.Status != "PRINTED"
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
                                        WorkflowName = "", // w.WorkflowName,
                                        RoleId = 0, // w.RoleId,
                                        RoleName = r.RoleName,
                                        Perusahaan = c.EquipmentCompanyName,
                                        Nama = c.CreatedName,
                                        //DocId = p.Id,
                                        DocIdString = c.Id,
                                        Tanggal = c.SubmitionDate,
                                        Status = c.Status,
                                        Pengajuan = "COMMISSIONING",
                                        TipePengajuan = c.SubmissionType,
                                        Nik = c.CreatedBy,
                                        Departemen = c.EquipmentDepartment,
                                        IsByDepartment = w.IsByDepartment,
                                        IsCurrentDocument = ra.IsCurrentDocument,
                                        Level = ra.LevelApproval,
                                        EquipmentNo = c.EquipmentNo,
                                        IsApproveIc = w.IsApproveIc ?? false,
                                    }).Where(o => o.Pengajuan != null).ToListAsync();

                /*querySpecialPermit = await (from ra in _dbcontext.RequestApprovals
                                            join sp in _dbcontext.SpecialPermits on ra.ReqId equals sp.ReqId
                                            join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id
                                            join r in _dbcontext.Roles on w.RoleId equals r.Id
                                            where ra.WorkflowId == w.Id
                                            && ra.IsCurrentDocument == true
                                            && ra.ReqRoleId == pagingData.RoleId
                                            && sp.Status != "CLOSED"
                                            && sp.Status != "PRINTED"*/

                querySpecialPermit = await (from ra in _dbcontext.RequestApprovals
                                            join sp in _dbcontext.SpecialPermits on ra.ReqId equals sp.ReqId
                                            join w in _dbcontext.Workflows on ra.WorkflowId equals w.Id into workflowJoin
                                            from w in workflowJoin.DefaultIfEmpty() // LEFT JOIN workflows
                                            join r in _dbcontext.Roles on w.RoleId equals r.Id into roleJoin
                                            from r in roleJoin.DefaultIfEmpty() // LEFT JOIN roles
                                            where ra.ReqRoleId == pagingData.RoleId
                                    && sp.Status != "CLOSED"
                                    && sp.Status != "PRINTED"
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
                                        WorkflowName = "", // w.WorkflowName,
                                        RoleId = 0, // w.RoleId,
                                        RoleName = "", // r.RoleName,
                                        Perusahaan = sp.ImplementingContractor,
                                        //Nama = p.Nama,
                                        //DocId = p.Id,
                                        DocIdString = sp.Id,
                                        Tanggal = sp.IssueDate,
                                        Status = sp.Status,
                                        Pengajuan = "SPECIAL_PERMIT",
                                        TipePengajuan = sp.ActivityType,
                                        Nik = sp.ApplicantNik,
                                        Departemen = sp.Department,
                                        IsByDepartment = w.IsByDepartment,
                                        IsCurrentDocument = ra.IsCurrentDocument,
                                        Level = ra.LevelApproval,
                                    }).Where(o => o.Pengajuan != null).ToListAsync();

                foreach (var item in sessionModule)
                {
                    if (item.ModuleName == "PERMIT")
                    {
                        if (item.IsApproveIc == false)
                        {
                            queryPermit = queryPermit.Where(o => o.CreatedCompanyId == session!.CompanyId).ToList();
                        }
                        
                        if (item.IsByDepartment == true)
                        {
                            queryPermit = queryPermit.Where(o => o.CreatedDepartmentId == session!.DepartmentId).ToList();
                        }
                    } else if (item.ModuleName == "SIMPER")
                    {
                        querySimper = querySimper.Where(o => o.Perusahaan == session!.CompanyName).ToList();
                        if (item.IsByDepartment == true)
                        {
                            querySimper = querySimper.Where(o => o.Departemen == session!.Department).ToList();
                        }
                    } else if (item.ModuleName == "COMMISSIONING")
                    {
                        queryCommissioning = queryCommissioning.Where(o => o.Perusahaan == session!.CompanyName).ToList();

                        if (item.IsByDepartment == true)
                        {
                            queryCommissioning = queryCommissioning.Where(o => o.Departemen!.ToLower() == session!.Department!.ToLower()).ToList();
                        }
                    }
                    else if (item.ModuleName == "SPECIAL_PERMIT")
                    {
                        // querySpecialPermit = querySpecialPermit.Where(o => o.Perusahaan == session!.CompanyName).ToList();

                        if (item.IsByDepartment == true)
                        {
                            querySpecialPermit = querySpecialPermit.Where(o => o.Departemen!.ToLower() == session!.Department!.ToLower()).ToList();
                        }
                    }
                }

                var finalQuery = queryPermit.Concat(querySimper).Concat(queryCommissioning).Concat(querySpecialPermit).OrderByDescending(o => o.ReqTime).ToList();
                var qCom = finalQuery.Where(o => o.Module == "COMMISSIONING").ToList();

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    /*finalQuery = finalQuery.Where(x => x.EmployeeId!.ToLower().Contains(pagingData.Search.ToLower()) 
                            || x.Nama!.ToLower().Contains(pagingData.Search.ToLower())
                            || x.Module!.ToLower().Contains(pagingData.Search.ToLower())
                            || x.StatusApproval!.ToLower().Contains(pagingData.Search.ToLower())
                            || x.RequestStatus!.ToLower().Contains(pagingData.Search.ToLower())).ToList();*/
                    finalQuery = finalQuery.Where(x => x.EmployeeId!.ToLower().Contains(pagingData.Search.ToLower())
                        || x.Nama!.ToLower().Contains(pagingData.Search.ToLower())
                        || x.Module!.ToLower().Contains(pagingData.Search.ToLower())
                        // || x.RequestStatus!.ToLower().Contains(pagingData.Search.ToLower())
                        || x.Perusahaan!.ToLower().Contains(pagingData.Search.ToLower())
                        || x.Pengajuan!.ToLower().Contains(pagingData.Search.ToLower())
                    ).ToList();
                }

                if (!string.IsNullOrEmpty(pagingData.ReqStatus))
                {
                    finalQuery = finalQuery.Where(o => o.RequestStatus == pagingData.ReqStatus).ToList();
                }

                // Hitung total data sebelum paging
                var totalRecords = finalQuery.Count();

                // Terapkan paging: Skip dan Take
                var pagedResult = finalQuery.OrderByDescending(x => x.ReqTime)
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize) // Skip berdasarkan halaman dan ukuran halaman
                    .Take(pagingData.PageSize) // Ambil jumlah data yang ditentukan
                    .Distinct() // Pastikan data tidak duplikat
                    .ToList();

                response = new ResponsePaging<List<RequestApprovalDto>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalRecords,
                    RecordsFiltered = totalRecords,
                    Data = pagedResult,
                };

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
            }
            catch (Exception ex)
            {
                return BadRequest( new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("card/{nik}")]
        public async Task<IActionResult> GetCard(string nik)
        {
            try
            {
                var card = await _dbcontext.EmployeeCards.Where(o => o.Nik == nik).FirstOrDefaultAsync();
                if (card == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Data not found" });
                }
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = card });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }

        [Authorize]
        [HttpPost("updateprinted/{id}")]
        public async Task<IActionResult> UpdatePrinted(int id, [FromBody] UserSession userSession)
        {
            try
            {
                var permit = await _dbcontext.Permits.FindAsync(id);
                if (permit == null)
                {
                    return NotFound("Data permit not found");
                }
                permit.Tercetak = permit.Tercetak ?? 0 + 1;
                permit.WaktuTercetak = DateTime.Now;
                permit.Status = StatusApproval.PRINTED;
                _dbcontext.Entry(permit).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                var ra = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId && o.IsCurrentDocument == true).FirstOrDefaultAsync();
                if (ra == null)
                {
                    return NotFound("Data request approval not found");
                }
                ra.RequestStatus = StatusApproval.PRINTED;
                ra.ActionBy = userSession.Users!.EmployeeId;
                ra.ActionTime = DateTime.Now;
                ra.ActionByName = userSession.Users.FullName;
                _dbcontext.Entry(ra).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = permit });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }
    }
}
