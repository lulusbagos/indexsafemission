using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Reflection.Emit;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private readonly HanomanDbContext _oneDbContext;
        private IConfiguration _config;
        
        public NotificationController(AppDbContext context, HanomanDbContext oneDbContext, IConfiguration configuration)
        {
            _dbcontext = context;
            _oneDbContext = oneDbContext;
            _config = configuration;
        }

        [Authorize]
        [HttpGet("gets/limit")]
        public async Task<IActionResult> Gets([FromBody] ParameterNotification param)
        {
            int total = 0;
            try
            {
                var notifications = await _dbcontext.Notifications.Where(x => x.RoleId == param.RoleId).ToListAsync();
                var requestApprovals = await _dbcontext.RequestApprovals.ToListAsync();
                // var karyawans = await _oneDbContext.Karyawans.ToListAsync();

                var result = from notif in notifications
                    join ra in requestApprovals on notif.ReqAppovalId equals ra.Id
                    select new Notification
                    {
                        Id = notif.Id,
                        Title = notif.Title,
                        IsRead = notif.IsRead,
                        DocId = notif.DocId,
                        PriorityType = notif.PriorityType,
                        ReqAppovalId = notif.ReqAppovalId,
                        EmployeeId = ra.EmployeeId,
                        ReqId = ra.ReqId,
                        RoleId = ra.ReqRoleId,
                        Module = ra.Module,
                        ReadAt = notif.ReadAt,
                        ReadBy = notif.ReadBy,
                        CreatedBy = notif.CreatedBy,
                        CreatedName = notif.CreatedName, // k.NamaLengkap,
                        CreatedAt = notif.CreatedAt,
                    };

                total = result.ToList().Count();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result.OrderByDescending(o => o.CreatedAt).Take(param!.Limit ?? 5), Total = total });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Notification>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Notification> result = new List<Notification>();
            if (pagingData.PageNumber <= 0 || pagingData.PageSize <= 0)
            {
                return BadRequest("Page number and page size must be greater than 0.");
            }

            var totalData = 0; // Menghitung total pengguna
            if (!string.IsNullOrEmpty(pagingData.Search))
            {
                totalData = await _dbcontext.Notifications.Where(c => c.EmployeeId!.Contains(pagingData.Search) || c.Title!.Contains(pagingData.Search))
                    .CountAsync();
                result = await _dbcontext.Notifications
                    .Where(c => c.Title!.Contains(pagingData.Search) || c.EmployeeId!.Contains(pagingData.Search) || c.IsRead == pagingData.Status)
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)  // Melewatkan jumlah pengguna sesuai dengan halaman
                    .Take(pagingData.PageSize)                    // Mengambil sesuai dengan pageSize
                    .ToListAsync();
            }
            else
            {
                totalData = await _dbcontext.Notifications.CountAsync();
                result = await _dbcontext.Notifications
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)  // Melewatkan jumlah pengguna sesuai dengan halaman
                    .Take(pagingData.PageSize)                    // Mengambil sesuai dengan pageSize
                    .ToListAsync();
            }


            var response = new ResponsePaging<List<Notification>>
            {
                Draw = pagingData.Draw, // Nomor ID permintaan yang dikirim oleh DataTables
                RecordsTotal = totalData, // Total records yang ada di server
                RecordsFiltered = totalData, // Total records setelah filtering (bisa berbeda jika ada filter pencarian)
                Data = result,
            };

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Notification>> Get(int id)
        {
            var result = await _dbcontext.Notifications.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Notification>> Create([FromBody] Notification request)
        {
            string title = request.Title!;
            try
            {
                var ra = _dbcontext.RequestApprovals.FirstOrDefault(x => x.Id == request.ReqAppovalId);
                if (ra != null)
                {
                    if (ra.RequestStatus == StatusApproval.REJECTED)
                    {
                        title = $"{request.Module} of {request.DocName} has been {StatusApproval.REJECTED}";
                        //Notification another = new Notification(request);
                        Notification another = JsonConvert.DeserializeObject<Notification>(JsonConvert.SerializeObject(request))!;
                        another!.Title = title;
                        another.RoleId = 2;
                        bool create = await CreateAnother(another);
                    }
                    else
                    {
                        title = $"{request.Module} of {request.DocName} need approval";
                    }
                }
                var workflow = await _dbcontext.Workflows.Where(o => o.ModuleId == Module.GetValue(request.Module!)).ToListAsync();
                var wf = workflow.FirstOrDefault(x => x.RoleId == request.RoleId);

                var newWf = workflow.Find(x => x.Level == (wf!.Level+1));
                if (newWf == null) title = "Ready to print";

                var data = new Notification
                {
                    Title = title,
                    Description = request.Description,
                    EmployeeId = request.EmployeeId,
                    RoleId = request.RoleId,
                    PriorityType = request.PriorityType,
                    IsRead = request.IsRead,
                    ReqAppovalId = request.ReqAppovalId,
                    DocId = request!.DocId,
                    ReqId = request.ReqId,
                    CreatedBy = request.CreatedBy,
                    CreatedAt = DateTime.Now,
                    CreatedName = request.CreatedName,
                };

                _dbcontext.Notifications.Add(data);
                await _dbcontext.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = data.Id }, data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        private async Task<bool> CreateAnother(Notification request)
        {
            string title = request.Title!;

            var data = new Notification
            {
                Title = title,
                Description = request.Description,
                EmployeeId = request.EmployeeId,
                RoleId = request.RoleId,
                PriorityType = request.PriorityType,
                IsRead = request.IsRead,
                ReqAppovalId = request.ReqAppovalId,
                DocId = request!.DocId,
                ReqId = request.ReqId,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.Now,
                CreatedName = request.CreatedName,
            };

            _dbcontext.Notifications.Add(data);
            await _dbcontext.SaveChangesAsync();

            return true;
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Notification request)
        {
            var result = await _dbcontext.Notifications.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            result.Title = request.Title;
            result.Description = request.Description;
            result.EmployeeId = request.EmployeeId;
            result.RoleId = request.RoleId;
            result.PriorityType = request.PriorityType;

            _dbcontext.Entry(result).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _dbcontext.Notifications.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            _dbcontext.Notifications.Remove(result);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPut("changeread/byid/{id}")]
        public async Task<IActionResult> ChangeReadById(int id, [FromBody] Notification request)
        {
            var result = await _dbcontext.Notifications.Where(o => o.Id == id && o.IsRead == false).FirstOrDefaultAsync();
            if (result == null)
            {
                return NotFound();
            }

            result.IsRead = request.IsRead;
            result.ReadAt = DateTime.Now;
            result.ReadBy = request.ReadBy;

            _dbcontext.Entry(result).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPut("changeread/byreq/{reqId}")]
        public async Task<IActionResult> ChangeReadByReq(int reqId, [FromBody] Notification request)
        {
            var result = await _dbcontext.Notifications.Where(o => o.ReqAppovalId == reqId && o.IsRead == false).FirstOrDefaultAsync();
            if (result == null)
            {
                return NotFound();
            }

            result.IsRead = request.IsRead;
            result.ReadAt = DateTime.Now;
            result.ReadBy = request.ReadBy;

            _dbcontext.Entry(result).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }
    }
}
