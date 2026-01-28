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
    public class WorkflowController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public WorkflowController(AppDbContext context, IConfiguration configuration)
        {
            _dbcontext = context;
            _config = configuration;
        }

        [HttpGet("gets")]
        [Authorize]
        public async Task<IActionResult> Gets()
        {
            List<Workflow> workflows = new List<Workflow>();
            var response = new ResponseData<List<Workflow>>();
            try
            {
                // var result = _dbcontext.Roles.ToList();
                // return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
                IQueryable<Workflow> workflowQuery = _dbcontext.Workflows;

                // Perform join with Company table based on perusahaan (permit.perusahaan = company.code)
                var queryWithJoin = await (from workflow in workflowQuery
                                           join role in _dbcontext.Roles on workflow.RoleId equals role.Id into roleJoin
                                           from role in roleJoin.DefaultIfEmpty()  // Left join to include all workflows even without role match
                                           orderby workflow.ModuleId
                                           select new
                                           {
                                               Workflow = workflow,
                                               Role = role
                                           }).ToListAsync();

                var pagedResult = queryWithJoin
                    .OrderBy(o => o.Workflow.CompanyId).ThenBy(o => o.Workflow.ModuleId).ThenBy(o => o.Workflow.Level).ToList();

                workflows = pagedResult.Select(x => {
                    x.Workflow.RoleName = x.Role?.RoleName;
                    return x.Workflow;
                }).ToList();

                response = new ResponseData<List<Workflow>>
                {
                    IsError = false,
                    Message = "success",
                    Data = workflows,
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                response = new ResponseData<List<Workflow>>
                {
                    Message = ex.Message,
                    IsError = true,
                };
                return BadRequest(response);
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Workflow>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Workflow> workflows = new List<Workflow>();
            var response = new ResponsePaging<List<Workflow>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalData = 0;

                IQueryable<Workflow> workflowQuery = _dbcontext.Workflows;

                var queryWithJoin = from workflow in workflowQuery
                    join role in _dbcontext.Roles on workflow.RoleId equals role.Id into roleJoin
                    from role in roleJoin.DefaultIfEmpty()  // Left join to include all workflows even without role match
                    orderby workflow.ModuleId
                                    select new
                    {
                        Workflow = workflow,
                        Role = role
                    };

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    queryWithJoin = queryWithJoin.Where(x =>
                        x.Workflow.ModuleName!.Contains(pagingData.Search) ||
                        x.Workflow.WorkflowName.Contains(pagingData.Search) ||
                        x.Workflow.RoleName!.Contains(pagingData.Search) ||
                        (x.Role != null && x.Role.RoleName.Contains(pagingData.Search)));
                }
                totalData = await queryWithJoin.CountAsync();

                var pagedResult = await queryWithJoin.OrderBy(o => o.Workflow.CompanyId)
                    .OrderBy(o => o.Workflow.ModuleId).OrderBy(o => o.Workflow.Level)
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                    .Take(pagingData.PageSize)
                    .ToListAsync();
                
                workflows = pagedResult.Select(x => {
                    x.Workflow.RoleName = x.Role?.RoleName;
                    return x.Workflow;
                }).ToList();

                response = new ResponsePaging<List<Workflow>>
                {
                    Draw = pagingData.Draw, // Nomor ID permintaan yang dikirim oleh DataTables
                    RecordsTotal = totalData, // Total records yang ada di server
                    RecordsFiltered = totalData, // Total records setelah filtering (bisa berbeda jika ada filter pencarian)
                    Data = workflows, // Data yang akan ditampilkan pada halaman saat ini
                };
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<Workflow>>
                {
                    Draw = pagingData.Draw,
                    Message = ex.Message,
                    IsError = true,
                };
                return BadRequest(response);
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Workflow>> Get(int id)
        {
            var result = await _dbcontext.Workflows.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            // return Ok(result);
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpPost("Create")]
        public async Task<ActionResult<Roles>> Create([FromBody] Workflow request)
        {
            var workflow = new Workflow
            {
                ModuleId = request.ModuleId,
                ModuleName = request.ModuleName,
                WorkflowName = request.WorkflowName,
                RoleId = request.RoleId,
                WorkflowType = request.WorkflowType,
                Level = request.Level,
                IsNeedApproval = request.IsNeedApproval,
                IsByDepartment = request.IsByDepartment,
            };

            _dbcontext.Workflows.Add(workflow);
            await _dbcontext.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = request.Id }, workflow);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Workflow request)
        {
            var workflow = await _dbcontext.Workflows.FindAsync(id);
            if (workflow == null)
            {
                return NotFound();
            }

            workflow.ModuleId = request.ModuleId;
            workflow.ModuleName = request.ModuleName;
            workflow.WorkflowName = request.WorkflowName;
            workflow.RoleId = request.RoleId;
            workflow.WorkflowType = request.WorkflowType;
            workflow.Level = request.Level;
            workflow.IsNeedApproval = request.IsNeedApproval;
            workflow.IsByDepartment = request.IsByDepartment;

            _dbcontext.Entry(workflow).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = workflow });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var workflow = await _dbcontext.Workflows.FindAsync(id);
            if (workflow == null)
            {
                return NotFound();
            }

            _dbcontext.Workflows.Remove(workflow);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = workflow });
        }
    }
}
