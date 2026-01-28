using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        public LocationController(AppDbContext context, IConfiguration configuration)
        {
            _dbcontext = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Location>>> Gets()
        {
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = await _dbcontext.Locations.ToListAsync() });
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Location>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Location> locations = new List<Location>();
            if (pagingData.PageNumber <= 0 || pagingData.PageSize <= 0)
            {
                return BadRequest("Page number and page size must be greater than 0.");
            }

            var totalLocation = 0; // Menghitung total pengguna
            if (!string.IsNullOrEmpty(pagingData.Search))
            {
                totalLocation = await _dbcontext.Locations.Where(c => c.Code.Contains(pagingData.Search) || c.LocationName.Contains(pagingData.Search))
                    .CountAsync();
                locations = await _dbcontext.Locations
                    .Where(c => c.Code.Contains(pagingData.Search) || c.LocationName.Contains(pagingData.Search))
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)  // Melewatkan jumlah pengguna sesuai dengan halaman
                    .Take(pagingData.PageSize)                    // Mengambil sesuai dengan pageSize
                    .ToListAsync();
            } else
            {
                totalLocation = await _dbcontext.Locations.CountAsync();
                locations = await _dbcontext.Locations
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)  // Melewatkan jumlah pengguna sesuai dengan halaman
                    .Take(pagingData.PageSize)                    // Mengambil sesuai dengan pageSize
                    .ToListAsync();
            }
            

            var response = new ResponsePaging<List<Location>>
            {
                Draw = pagingData.Draw, // Nomor ID permintaan yang dikirim oleh DataTables
                RecordsTotal = totalLocation, // Total records yang ada di server
                RecordsFiltered = totalLocation, // Total records setelah filtering (bisa berbeda jika ada filter pencarian)
                Data = locations,
            };

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Location>> Get(int id)
        {
            var result = await _dbcontext.Locations.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Location>> Create([FromBody] Location request)
        {
            var result = new Location
            {
                Code = request.Code,
                LocationName = request.LocationName,
                /*CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow*/
            };

            _dbcontext.Locations.Add(result);
            await _dbcontext.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = result.Code }, result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Location request)
        {
            var result = await _dbcontext.Locations.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            result.Code = request.Code;
            result.LocationName = request.LocationName;
            /*location.UpdatedAt = DateTime.UtcNow;*/

            _dbcontext.Entry(result).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _dbcontext.Locations.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            _dbcontext.Locations.Remove(result);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }
    }
}
