using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Linq.Expressions;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public EquipmentController(AppDbContext context, IConfiguration configuration)
        {
            _dbcontext = context;
            _config = configuration;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Gets()
        {
            try
            {
                var result = _dbcontext.Equipments.ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Equipment>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Equipment> equipment = new List<Equipment>();
            var response = new ResponsePaging<List<Equipment>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalData = 0;

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    totalData = await _dbcontext.Equipments
                        .Where(c => c.EqpProduct!.ToLower().Contains(pagingData.Search) 
                        || c.EqpCategory!.ToLower().Contains(pagingData.Search)
                        || c.EqpModel!.ToLower().Contains(pagingData.Search) 
                        || c.CompanyOwner!.ToLower().Contains(pagingData.Search)
                        || c.EqpType!.ToLower().Contains(pagingData.Search))
                        .CountAsync();
                    equipment = await _dbcontext.Equipments
                        .Where(c => c.EqpProduct!.ToLower().Contains(pagingData.Search) 
                        || c.EqpCategory!.ToLower().Contains(pagingData.Search)
                        || c.EqpModel!.ToLower().Contains(pagingData.Search) 
                        || c.CompanyOwner!.ToLower().Contains(pagingData.Search)
                        || c.EqpType!.ToLower().Contains(pagingData.Search))
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }
                else
                {
                    totalData = await _dbcontext.Equipments.CountAsync();
                    equipment = await _dbcontext.Equipments
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }

                response = new ResponsePaging<List<Equipment>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalData,
                    RecordsFiltered = totalData,
                    Data = equipment,
                    IsError = false
                };
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<Equipment>>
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
        public async Task<ActionResult<Equipment>> Get(int id)
        {
            var result = await _dbcontext.Equipments.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            // return Ok(result);
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpGet("category/list")]
        public async Task<IActionResult> GetsCategory()
        {
            var response = new ResponseData<List<string>>();
            try
            {
                var distinctEqpCategory = await _dbcontext.Equipments
                        .Select(e => e.EqpCategory)
                        .Distinct()
                        .OrderBy(e => e)
                        .ToListAsync();
                response = new ResponseData<List<string>>
                {
                    Status = StatusCodes.Status200OK,
                    Data = distinctEqpCategory ?? null,
                    IsError = false,
                    Message = "success",
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
        }

        [Authorize]
        [HttpGet("byCategory/{find}")]
        public async Task<IActionResult> GetTypeByCategory(string find)
        {
            var response = new ResponseData<List<string>>();
            try
            {
                if (string.IsNullOrEmpty(find))
                {
                    var distinctEqpTypes = await _dbcontext.Equipments
                        .Where(e => !string.IsNullOrEmpty(e.EqpType))  // Memastikan hanya nilai yang tidak null atau kosong yang diproses
                        .Select(e => e.EqpType)  // Mengambil hanya kolom eqp_type
                        .Distinct()  // Mengambil nilai yang berbeda (distinct)
                        .OrderBy(e => e)  // Mengurutkan berdasarkan eqp_type
                        .ToListAsync();  // Menjalankan query secara asynchronous
                    response = new ResponseData<List<string>>
                    {
                        Status = StatusCodes.Status200OK,
                        Data = distinctEqpTypes ?? null,
                        IsError = false,
                        Message = "success",
                    };
                    return Ok(response);
                } else
                {
                    var distinctEqpTypes = await _dbcontext.Equipments
                        .Where(e => e.EqpCategory!.ToLower() == find.ToLower())  // Memastikan hanya nilai yang tidak null atau kosong yang diproses
                        .Select(e => e.EqpType)  // Mengambil hanya kolom eqp_type
                        .Distinct()  // Mengambil nilai yang berbeda (distinct)
                        .OrderBy(e => e)  // Mengurutkan berdasarkan eqp_type
                        .ToListAsync();  // Menjalankan query secara asynchronous
                    response = new ResponseData<List<string>>
                    {
                        Status = StatusCodes.Status200OK,
                        Data = distinctEqpTypes ?? null,
                        IsError = false,
                        Message = "success",
                    };
                    return Ok(response);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
        }

        [Authorize]
        [HttpGet("company/list/{find}")]
        public async Task<IActionResult> GetListCompany(string find)
        {
            var response = new ResponseData<List<string>>();
            try
            {
                if (find == "all")
                {
                    var distinctEqpTypes = await _dbcontext.Equipments
                        .Where(e => !string.IsNullOrEmpty(e.CompanyOwner))  // Memastikan hanya nilai yang tidak null atau kosong yang diproses
                        .Select(e => e.CompanyOwner)  // Mengambil hanya kolom eqp_type
                        .Distinct()  // Mengambil nilai yang berbeda (distinct)
                        .OrderBy(e => e)  // Mengurutkan berdasarkan eqp_type
                        .ToListAsync();  // Menjalankan query secara asynchronous
                    response = new ResponseData<List<string>>
                    {
                        Status = StatusCodes.Status200OK,
                        Data = distinctEqpTypes ?? null,
                        IsError = false,
                        Message = "success",
                    };
                    return Ok(response);
                }
                else
                {
                    var distinctEqpTypes = await _dbcontext.Equipments
                        .Where(e => e.CompanyOwner!.ToLower().Contains(find.ToLower()))  // Memastikan hanya nilai yang tidak null atau kosong yang diproses
                        .Select(e => e.CompanyOwner)  // Mengambil hanya kolom eqp_type
                        .Distinct()  // Mengambil nilai yang berbeda (distinct)
                        .OrderBy(e => e)  // Mengurutkan berdasarkan eqp_type
                        .ToListAsync();  // Menjalankan query secara asynchronous
                    response = new ResponseData<List<string>>
                    {
                        Status = StatusCodes.Status200OK,
                        Data = distinctEqpTypes ?? null,
                        IsError = false,
                        Message = "success",
                    };
                    return Ok(response);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
        }

        [Authorize]
        [HttpGet("list/{find}")]
        public IActionResult GetListEquipment(string find)
        {
            try
            {
                List<Equipment> result = new List<Equipment>();
                if (find == "all")
                {
                    result = _dbcontext.Equipments.ToList();
                    return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
                }
                result = _dbcontext.Equipments.Where(o => o.EqpNumber!.ToLower().Contains(find.ToLower())).ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }
        }
    }
}
