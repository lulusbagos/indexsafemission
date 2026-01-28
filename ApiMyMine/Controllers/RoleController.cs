using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public RoleController(AppDbContext context, IConfiguration configuration)
        {
            _dbcontext = context;
            _config = configuration;
        }

        [Authorize]
        [HttpGet]
        public IActionResult Gets()
        {
            try
            {
                var result = _dbcontext.Roles.OrderBy(o=> o.Id).ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Roles>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Roles> roles = new List<Roles>();
            var response = new ResponsePaging<List<Roles>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalData = 0;

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    totalData = await _dbcontext.Roles
                        .Where(c => c.RoleName.Contains(pagingData.Search))
                        .CountAsync();
                    roles = await _dbcontext.Roles.Where(c => c.RoleName.Contains(pagingData.Search))
                        .OrderBy(c => c.Id)
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }
                else
                {
                    totalData = await _dbcontext.Roles.CountAsync();
                    roles = await _dbcontext.Roles
                        .OrderBy(c => c.Id)
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }

                response = new ResponsePaging<List<Roles>>
                {
                    Draw = pagingData.Draw, // Nomor ID permintaan yang dikirim oleh DataTables
                    RecordsTotal = totalData, // Total records yang ada di server
                    RecordsFiltered = totalData, // Total records setelah filtering (bisa berbeda jika ada filter pencarian)
                    Data = roles, // Data yang akan ditampilkan pada halaman saat ini
                    IsError = false
                };
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<Roles>>
                {
                    Draw = pagingData.Draw,
                    Message = ex.Message,
                    IsError = true,
                };
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Roles>> Get(int id)
        {
            var result = await _dbcontext.Roles.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            // return Ok(result);
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Roles>> Create([FromBody] Roles request)
        {
            var roles = new Roles
            {
                RoleName = request.RoleName,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                UpdatedBy = request.UpdatedBy,
                UpdatedAt = DateTime.UtcNow
            };

            _dbcontext.Roles.Add(roles);
            await _dbcontext.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = request.Id }, roles);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Roles request)
        {
            var roles = await _dbcontext.Roles.FindAsync(id);
            if (roles == null)
            {
                return NotFound();
            }

            roles.RoleName = request.RoleName;
            roles.UpdatedBy = request.UpdatedBy;
            roles.UpdatedAt = DateTime.UtcNow;

            _dbcontext.Entry(roles).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = roles });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var roles = await _dbcontext.Roles.FindAsync(id);
            if (roles == null)
            {
                return NotFound();
            }

            _dbcontext.Roles.Remove(roles);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = roles });
        }
    }
}
