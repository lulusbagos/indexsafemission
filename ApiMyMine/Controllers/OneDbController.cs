using AutoMapper;
using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using CoreApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OneDbController : ControllerBase
    {
        private readonly FtpService _ftpService;
        private readonly OneDbContext _oneDbContext;
        private readonly IMapper _mapper;

        public OneDbController(OneDbContext oneDbContext, IMapper mapper, IConfiguration configuration)
        {
            _oneDbContext = oneDbContext;
            _mapper = mapper;
            _ftpService = new FtpService(configuration);
        }

        [HttpGet("employee/get/byid/{id}")]
        public async Task<IActionResult> EmployeeGetById(int id)
        {
            try
            {
                var response = await _oneDbContext.Personals.FindAsync(id);
                if (response == null) { 
                    return NotFound();
                }

                //var employeeDto = _mapper.Map<EmployeeDto>(response);
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [HttpGet("sim/gets")]
        public async Task<IActionResult> SimGets(int id)
        {
            try
            {
                var sim = await _oneDbContext.Sims.ToListAsync();
                if (sim == null)
                {
                    return NotFound();
                }

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = sim });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [HttpGet("sim/get/byid/{id}")]
        public async Task<IActionResult> SimGetById(int id)
        {
            try
            {
                var vw = await _oneDbContext.Employees.Where(o => o.IdPersonal == id).FirstOrDefaultAsync();
                if (vw == null)
                {
                    return NotFound();
                }
                //var sim = await _oneDbContext.SimKaryawans.FindAsync(id);
                var sim = await (from sk in _oneDbContext.SimKaryawans
                                 join ms in _oneDbContext.Sims on sk.IdSim equals ms.IdSim
                                 where sk.IdSimKary == id
                                 select new SimKaryawanDto
                                 {
                                     Id = sk.IdSim,
                                     SimId = sk.IdSim,
                                     TypeSim = ms.SimValue,
                                     ExpiredDate = sk.TglExpSim,
                                     Description = sk.KetSimKary,
                                     UrlFile = sk.UrlFile,
                                     UrlFilePath = $"/home/onedb_kary/sim/{vw.IdMPerusahaan}/{sk.UrlFile}",
                                 }
                                ).FirstOrDefaultAsync();
                if (sim == null)
                {
                    return NotFound();
                }

                string path1 = sim.UrlFilePath!;
                string path2 = $"/home/onedb_kary/simper/{vw.IdMPerusahaan}/{sim.UrlFile}";
                bool exists = await _ftpService.FileExistsAsync(path1);

                sim.UrlFilePath = await _ftpService.FileExistsAsync(path1) ? path1 :
                  await _ftpService.FileExistsAsync(path2) ? path2 :
                  "NOT_FOUND";

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = sim });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        [HttpGet("sim/get/bypersonid/{id}")]
        public async Task<IActionResult> SimGetByPeronalId(int id)
        {
            try
            {
                var vw = await _oneDbContext.Employees.Where(o => o.IdPersonal == id).FirstOrDefaultAsync();
                if (vw == null) {
                    return NotFound();
                }
                //var sim = await _oneDbContext.SimKaryawans.Where(o => o.IdPersonal == id).FirstOrDefaultAsync();
                var sim = await (from sk in _oneDbContext.SimKaryawans
                                 join ms in _oneDbContext.Sims on sk.IdSim equals ms.IdSim
                                 where sk.IdPersonal == id
                                 select new SimKaryawanDto
                                 {
                                     Id = sk.IdSim,
                                     PersonalId = sk.IdPersonal,
                                     SimId = sk.IdSim,
                                     TypeSim = ms.SimValue,
                                     ExpiredDate = sk.TglExpSim,
                                     Description = sk.KetSimKary,
                                     UrlFile = sk.UrlFile,
                                     UrlFilePath = $"/home/onedb_kary/sim/{vw.IdMPerusahaan}/{sk.UrlFile}",
                                 }
                                ).FirstOrDefaultAsync();

                if (sim == null)
                {
                    return NotFound();
                }

                string path1 = sim.UrlFilePath!;
                string path2 = $"/home/onedb_kary/simper/{vw!.IdMPerusahaan}/{sim.UrlFile}";
                bool exists = await _ftpService.FileExistsAsync(path1);

                sim.UrlFilePath = await _ftpService.FileExistsAsync(path1) ? path1 :
                  await _ftpService.FileExistsAsync(path2) ? path2 :
                  "NOT_FOUND";

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = sim });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
            }
        }

        // GET: api/Mcu/gets
        [HttpGet("mcu/gets")]
        public async Task<ActionResult<IEnumerable<McuDto>>> McuGetAll()
        {
            try
            {
                var mcus = await _oneDbContext.Mcus.OrderByDescending(o => o.TglMcu).ToListAsync();
                var mcusDto = _mapper.Map<List<McuDto>>(mcus);
                return Ok(mcusDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Mcu/{id}
        [HttpGet("mcu/get/byid/{id}")]
        public async Task<ActionResult<McuDto>> McuGetById(int id)
        {
            var mcu = await _oneDbContext.Mcus.FindAsync(id);
            if (mcu == null)
            {
                return NotFound();
            }

            var mcuDto = _mapper.Map<McuDto>(mcu);
            return Ok(mcuDto);
        }

        // GET: api/Mcu/get/{id}
        [HttpGet("mcu/get/byperson/{personId}")]
        public async Task<IActionResult> GetMcu(int personId)
        {
            /*var result = await _oneDbContext.Mcus.Where(o => o.IdPersonal == personId).FirstOrDefaultAsync();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });*/
            var mcu = await _oneDbContext.Mcus.Where(o => o.IdPersonal == personId).FirstOrDefaultAsync();
            if (mcu == null)
            {
                return NotFound();
            }

            var mcuDto = _mapper.Map<McuDto>(mcu);
            return Ok(mcuDto);
        }

        // POST: api/Mcu
        [HttpPost]
        public async Task<ActionResult<McuDto>> McuCreate(McuDto mcuDto)
        {
            var mcu = _mapper.Map<Mcu>(mcuDto);

            // Set tgl_buat dan tgl_edit default saat create
            mcu.TglBuat = DateTime.Now;
            mcu.TglEdit = DateTime.Now;

            _oneDbContext.Mcus.Add(mcu);
            await _oneDbContext.SaveChangesAsync();

            var createdDto = _mapper.Map<McuDto>(mcu);
            return CreatedAtAction(nameof(McuGetById), new { id = mcu.IdMcu }, createdDto);
        }

        // PUT: api/Mcu/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> McuUpdate(int id, McuDto mcuDto)
        {
            if (id != mcuDto.IdMcu)
            {
                return BadRequest();
            }

            var mcu = await _oneDbContext.Mcus.FindAsync(id);
            if (mcu == null)
            {
                return NotFound();
            }

            // Map DTO ke Entity
            _mapper.Map(mcuDto, mcu);

            // Update tgl_edit
            mcu.TglEdit = DateTime.Now;

            try
            {
                await _oneDbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!McuExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Mcu/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> McuDelete(int id)
        {
            var mcu = await _oneDbContext.Mcus.FindAsync(id);
            if (mcu == null)
            {
                return NotFound();
            }

            _oneDbContext.Mcus.Remove(mcu);
            await _oneDbContext.SaveChangesAsync();

            return NoContent();
        }

        private bool McuExists(int id)
        {
            return _oneDbContext.Mcus.Any(e => e.IdMcu == id);
        }
    }
}
