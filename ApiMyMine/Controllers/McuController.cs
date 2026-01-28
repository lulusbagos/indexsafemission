using CoreApp.DBContext;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class McuController : ControllerBase
    {
        private IConfiguration _config;
        private readonly AppDbContext _appDbContext;

        public McuController(AppDbContext appContext, IConfiguration configuration)
        {
            _appDbContext = appContext;
            _config = configuration;
        }

        [Authorize]
        [HttpGet("gets")]
        public async Task<IActionResult> Gets()
        {
            try
            {
                var result = await _appDbContext.EmployeeMcus.OrderByDescending(x => x.McuDate).ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var data = await _appDbContext.EmployeeMcus.FindAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeMcu model)
        {
            model.Id = Guid.NewGuid();
            model.CreatedAt = DateTime.UtcNow;
            _appDbContext.EmployeeMcus.Add(model);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EmployeeMcu model)
        {
            var data = await _appDbContext.EmployeeMcus.FindAsync(id);
            if (data == null) return NotFound();

            // Update field satu-satu (atau bisa gunakan AutoMapper)
            data.EmployeeId = model.EmployeeId;
            data.McuDate = model.McuDate;
            data.McuResult = model.McuResult;
            data.McuDescription = model.McuDescription;
            data.FollowUpDate = model.FollowUpDate;
            data.FollowUpResult = model.FollowUpResult;
            data.FollowUpDescription = model.FollowUpDescription;
            data.UpdatedBy = model.UpdatedBy;
            data.UpdatedAt = DateTime.UtcNow;

            await _appDbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var data = await _appDbContext.EmployeeMcus.FindAsync(id);
            if (data == null) return NotFound();
            _appDbContext.EmployeeMcus.Remove(data);
            await _appDbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
