using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimperScheduleController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private readonly ILogger<SimperScheduleController> _logger;

        public SimperScheduleController(AppDbContext context, ILogger<SimperScheduleController> logger)
        {
            _dbcontext = context;
            _logger = logger;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetSchedules([FromQuery] string? status, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var query = _dbcontext.SimperSchedules.AsQueryable();

                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(s => s.Status == status);
                }

                if (startDate.HasValue)
                {
                    query = query.Where(s => s.ScheduleDate >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(s => s.ScheduleDate <= endDate.Value);
                }

                var schedules = await (from schedule in query
                                       join simper in _dbcontext.Simpers on schedule.SimperId equals simper.Id
                                       join permit in _dbcontext.Permits on simper.PermitId equals permit.Id
                                       join simperUnit in _dbcontext.SimperUnit on simper.Id equals simperUnit.SimperId
                                       select new SimperScheduleDto
                                       {
                                           Id = schedule.Id,
                                           SimperId = schedule.SimperId,
                                           ReqId = schedule.ReqId,
                                           EmployeeId = schedule.EmployeeId,
                                           EmployeeName = permit.Nama,
                                           Nik = permit.Nik,
                                           Department = permit.Departemen,
                                           Company = permit.Perusahaan,
                                           ScheduleDate = schedule.ScheduleDate,
                                           ScheduleTime = schedule.ScheduleTime,
                                           Location = schedule.Location,
                                           TestType = schedule.TestType,
                                           Notes = schedule.Notes,
                                           Status = schedule.Status,
                                           Result = schedule.Result,
                                           ScoreTheory = schedule.ScoreTheory,
                                           ScorePractice = schedule.ScorePractice,
                                           JenisSimper = simper.JenisSimper,
                                           Kendaraan = simperUnit.Kendaraan,
                                           CreatedBy = schedule.CreatedBy,
                                           CreatedAt = schedule.CreatedAt
                                       })
                                       .OrderBy(s => s.ScheduleDate)
                                       .ThenBy(s => s.ScheduleTime)
                                       .ToListAsync();

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = schedules });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE GET] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("calendar")]
        public async Task<IActionResult> GetCalendarEvents([FromQuery] DateTime? start, [FromQuery] DateTime? end)
        {
            try
            {
                var query = _dbcontext.SimperSchedules.AsQueryable();

                if (start.HasValue)
                {
                    query = query.Where(s => s.ScheduleDate >= start.Value.Date);
                }

                if (end.HasValue)
                {
                    query = query.Where(s => s.ScheduleDate <= end.Value.Date);
                }

                var events = await (from schedule in query
                                    join simper in _dbcontext.Simpers on schedule.SimperId equals simper.Id
                                    join permit in _dbcontext.Permits on simper.PermitId equals permit.Id
                                    select new CalendarEventDto
                                    {
                                        Id = schedule.Id.ToString(),
                                        Title = $"{permit.Nama} - {schedule.TestType}",
                                        Start = schedule.ScheduleDate.Add(schedule.ScheduleTime),
                                        End = schedule.ScheduleDate.Add(schedule.ScheduleTime).AddHours(2),
                                        BackgroundColor = schedule.Status == "COMPLETED" ? "#28a745" : 
                                                         schedule.Status == "CANCELLED" ? "#dc3545" : "#007bff",
                                        BorderColor = schedule.Status == "COMPLETED" ? "#28a745" : 
                                                     schedule.Status == "CANCELLED" ? "#dc3545" : "#007bff",
                                        TextColor = "#ffffff",
                                        ExtendedProps = new
                                        {
                                            scheduleId = schedule.Id,
                                            simperId = schedule.SimperId,
                                            reqId = schedule.ReqId,
                                            employeeId = schedule.EmployeeId,
                                            employeeName = permit.Nama,
                                            nik = permit.Nik,
                                            department = permit.Departemen,
                                            company = permit.Perusahaan,
                                            location = schedule.Location,
                                            testType = schedule.TestType,
                                            status = schedule.Status,
                                            result = schedule.Result,
                                            notes = schedule.Notes
                                        }
                                    })
                                    .ToListAsync();

                return Ok(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[CALENDAR GET] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSchedule(long id)
        {
            try
            {
                var schedule = await (from s in _dbcontext.SimperSchedules
                                      join simper in _dbcontext.Simpers on s.SimperId equals simper.Id
                                      join permit in _dbcontext.Permits on simper.PermitId equals permit.Id
                                      join simperUnit in _dbcontext.SimperUnit on simper.Id equals simperUnit.SimperId
                                      where s.Id == id
                                      select new SimperScheduleDto
                                      {
                                          Id = s.Id,
                                          SimperId = s.SimperId,
                                          ReqId = s.ReqId,
                                          EmployeeId = s.EmployeeId,
                                          EmployeeName = permit.Nama,
                                          Nik = permit.Nik,
                                          Department = permit.Departemen,
                                          Company = permit.Perusahaan,
                                          ScheduleDate = s.ScheduleDate,
                                          ScheduleTime = s.ScheduleTime,
                                          Location = s.Location,
                                          TestType = s.TestType,
                                          Notes = s.Notes,
                                          Status = s.Status,
                                          Result = s.Result,
                                          ScoreTheory = s.ScoreTheory,
                                          ScorePractice = s.ScorePractice,
                                          JenisSimper = simper.JenisSimper,
                                          Kendaraan = simperUnit.Kendaraan,
                                          CreatedBy = s.CreatedBy,
                                          CreatedAt = s.CreatedAt
                                      })
                                      .FirstOrDefaultAsync();

                if (schedule == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Schedule not found" });
                }

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = schedule });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE GET BY ID] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("by-reqid/{reqId}")]
        public async Task<IActionResult> GetByReqId(string reqId)
        {
            try
            {
                var schedule = await (from s in _dbcontext.SimperSchedules
                                      join simper in _dbcontext.Simpers on s.SimperId equals simper.Id
                                      join permit in _dbcontext.Permits on simper.PermitId equals permit.Id
                                      where s.ReqId == reqId
                                      select new SimperScheduleDto
                                      {
                                          Id = s.Id,
                                          SimperId = s.SimperId,
                                          ReqId = s.ReqId,
                                          EmployeeId = s.EmployeeId,
                                          EmployeeName = permit.Nama,
                                          Nik = permit.Nik,
                                          Department = permit.Departemen,
                                          Company = permit.Perusahaan,
                                          ScheduleDate = s.ScheduleDate,
                                          ScheduleTime = s.ScheduleTime,
                                          Location = s.Location,
                                          TestType = s.TestType,
                                          Notes = s.Notes,
                                          Status = s.Status,
                                          Result = s.Result,
                                          ScoreTheory = s.ScoreTheory,
                                          ScorePractice = s.ScorePractice,
                                          JenisSimper = simper.JenisSimper,
                                          CreatedBy = s.CreatedBy,
                                          CreatedAt = s.CreatedAt
                                      })
                                      .FirstOrDefaultAsync();

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = schedule });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE GET BY REQID] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateSchedule([FromBody] CreateScheduleDto request)
        {
            try
            {
                _logger.LogInformation("[SCHEDULE CREATE] Request received: {@Request}", request);

                var session = string.IsNullOrWhiteSpace(request.Session)
                    ? null
                    : JsonConvert.DeserializeObject<UserSession>(request.Session);

                if (session?.Users == null)
                {
                    return Unauthorized(new { Status = StatusCodes.Status401Unauthorized, Message = "Session tidak valid." });
                }

                // Check if schedule already exists for this SIMPER
                var existingSchedule = await _dbcontext.SimperSchedules
                    .FirstOrDefaultAsync(s => s.SimperId == request.SimperId && s.Status != "CANCELLED");

                if (existingSchedule != null)
                {
                    return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = "Jadwal sudah ada untuk SIMPER ini." });
                }

                // Get employee ID from SIMPER
                var simper = await _dbcontext.Simpers.FindAsync(request.SimperId);
                if (simper == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "SIMPER not found." });
                }

                var schedule = new SimperSchedule
                {
                    SimperId = request.SimperId,
                    ReqId = request.ReqId ?? simper.ReqId,
                    EmployeeId = simper.EmployeeId,
                    ScheduleDate = request.ScheduleDate,
                    ScheduleTime = request.ScheduleTime,
                    Location = request.Location,
                    TestType = request.TestType ?? "BOTH",
                    Notes = request.Notes,
                    Status = "SCHEDULED",
                    CreatedBy = session.Users.EmployeeId,
                    CreatedAt = DateTime.UtcNow
                };

                _dbcontext.SimperSchedules.Add(schedule);
                await _dbcontext.SaveChangesAsync();

                _logger.LogInformation("[SCHEDULE CREATE] Schedule created with ID: {ScheduleId}", schedule.Id);

                // TODO: Send notification to employee about the schedule

                return Ok(new
                {
                    Status = StatusCodes.Status201Created,
                    Message = "Jadwal berhasil dibuat.",
                    Data = schedule.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE CREATE] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSchedule(long id, [FromBody] CreateScheduleDto request)
        {
            try
            {
                var session = string.IsNullOrWhiteSpace(request.Session)
                    ? null
                    : JsonConvert.DeserializeObject<UserSession>(request.Session);

                if (session?.Users == null)
                {
                    return Unauthorized(new { Status = StatusCodes.Status401Unauthorized, Message = "Session tidak valid." });
                }

                var schedule = await _dbcontext.SimperSchedules.FindAsync(id);
                if (schedule == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Schedule not found." });
                }

                schedule.ScheduleDate = request.ScheduleDate;
                schedule.ScheduleTime = request.ScheduleTime;
                schedule.Location = request.Location;
                schedule.TestType = request.TestType;
                schedule.Notes = request.Notes;
                schedule.UpdatedBy = session.Users.EmployeeId;
                schedule.UpdatedAt = DateTime.UtcNow;

                _dbcontext.Entry(schedule).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "Jadwal berhasil diupdate.",
                    Data = schedule
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE UPDATE] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("result")]
        public async Task<IActionResult> UpdateResult([FromBody] UpdateScheduleResultDto request)
        {
            try
            {
                var session = string.IsNullOrWhiteSpace(request.Session)
                    ? null
                    : JsonConvert.DeserializeObject<UserSession>(request.Session);

                if (session?.Users == null)
                {
                    return Unauthorized(new { Status = StatusCodes.Status401Unauthorized, Message = "Session tidak valid." });
                }

                var schedule = await _dbcontext.SimperSchedules.FindAsync(request.Id);
                if (schedule == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Schedule not found." });
                }

                schedule.Result = request.Result;
                schedule.ScoreTheory = request.ScoreTheory;
                schedule.ScorePractice = request.ScorePractice;
                schedule.Status = "COMPLETED";
                schedule.Notes = request.Notes;
                schedule.UpdatedBy = session.Users.EmployeeId;
                schedule.UpdatedAt = DateTime.UtcNow;

                _dbcontext.Entry(schedule).State = EntityState.Modified;

                // Update SIMPER status based on result
                var simper = await _dbcontext.Simpers.FindAsync(schedule.SimperId);
                if (simper != null)
                {
                    simper.NilaiTeori = request.ScoreTheory;
                    simper.NilaiPraktek = request.ScorePractice;
                    simper.TesSimper = true;
                    
                    if (request.Result == "PASS")
                    {
                        simper.Status = StatusApproval.APPROVED;
                    }
                    else if (request.Result == "FAIL")
                    {
                        simper.Status = StatusApproval.REJECTED;
                    }
                    
                    _dbcontext.Entry(simper).State = EntityState.Modified;
                }

                await _dbcontext.SaveChangesAsync();

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "Hasil tes berhasil disimpan.",
                    Data = schedule
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE RESULT] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelSchedule(long id)
        {
            try
            {
                var schedule = await _dbcontext.SimperSchedules.FindAsync(id);
                if (schedule == null)
                {
                    return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Schedule not found." });
                }

                schedule.Status = "CANCELLED";
                schedule.UpdatedAt = DateTime.UtcNow;

                _dbcontext.Entry(schedule).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "Jadwal berhasil dibatalkan.",
                    Data = schedule
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SCHEDULE CANCEL] Error: {Message}", ex.Message);
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }
    }
}
