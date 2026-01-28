using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Buffers;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private readonly OneDbContext _oneDbContext;
        private IConfiguration _config;

        public CompanyController(AppDbContext context, OneDbContext oneDbContext, IConfiguration configuration)
        {
            _dbcontext = context;
            _oneDbContext = oneDbContext;
            _config = configuration;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Gets()
        {
            try
            {
                var result = _dbcontext.Companies.ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Company>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Company> companies = new List<Company>();
            var response = new ResponsePaging<List<Company>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalCompanies = 0;

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    totalCompanies = await _dbcontext.Companies
                        .Where(c => c.Code!.ToLower().Contains(pagingData.Search) || c.CompanyName!.ToLower().Contains(pagingData.Search))
                        .CountAsync();
                    companies = await _dbcontext.Companies.Where(c => c.Code!.ToLower().Contains(pagingData.Search) || c.CompanyName!.ToLower().Contains(pagingData.Search))
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }
                else
                {
                    totalCompanies = await _dbcontext.Companies.CountAsync();
                    companies = await _dbcontext.Companies
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }

                response = new ResponsePaging<List<Company>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalCompanies,
                    RecordsFiltered = totalCompanies,
                    Data = companies,
                    IsError = false
                };
            }
            catch (Exception ex) {
                response = new ResponsePaging<List<Company>>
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
        public async Task<ActionResult<Company>> Get(int id)
        {
            var result = await _dbcontext.Companies.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            // return Ok(result);
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Company>> Create([FromBody] Company request)
        {
            var company = new Company
            {
                Code = request.Code,
                CompanyName = request.CompanyName,
                Description = request.Description,
                CompanyEmail = request.CompanyEmail,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                UpdatedBy = request.UpdatedBy,
                UpdatedAt = DateTime.UtcNow
            };

            _dbcontext.Companies.Add(company);
            await _dbcontext.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = request.Id }, company);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Company request)
        {
            var company = await _dbcontext.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            company.Code = request.Code;
            company.CompanyName = request.CompanyName;
            company.CompanyEmail = request.CompanyEmail;
            company.Description = request.Description;
            company.Status = request.Status;
            company.UpdatedAt = DateTime.UtcNow;

            _dbcontext.Entry(company).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = company });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var company = await _dbcontext.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            _dbcontext.Companies.Remove(company);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = company });
        }

        [Authorize]
        [HttpGet("contractor/gets/{id}")]
        public async Task<IActionResult> GetsContractor(int id)
        {
            try
            {
                int parentId = id;
                int[] excludedIds = { 3, 4, 5 };

                var result = await (
                    from tmp in _oneDbContext.MPerusahaans
                    join tp in _oneDbContext.Perusahaans
                        on tmp.IdPerusahaan equals tp.IdPerusahaan
                    where tmp.IdParent == parentId
                          && !excludedIds.Contains(tp.IdPerusahaan)
                    select new
                        {
                            tmp.IdMPerusahaan,
                            tmp.IdParent,
                            tp.IdPerusahaan,
                            tp.NamaPerusahaan,
                            tp.KodePerusahaan
                        }
                    ).ToListAsync();

                List<UserAccess> access = new List<UserAccess>();
                foreach (var item in result) {
                    UserAccess userAccess = new UserAccess()
                    {
                        CompanyId = item.IdPerusahaan,
                        CompanyName = item.NamaPerusahaan,
                        CompanyCode = item.KodePerusahaan
                    };
                    access.Add(userAccess);
                }

                return Ok(access);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
        }
    }
}
