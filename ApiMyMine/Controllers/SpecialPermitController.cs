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
    public class SpecialPermitController : ControllerBase
    {
        private readonly HanomanDbContext _oneDbcontext;
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public SpecialPermitController(AppDbContext context, HanomanDbContext oneDbContext, IConfiguration configuration)
        {
            _oneDbcontext = oneDbContext;
            _dbcontext = context;
            _config = configuration;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Gets()
        {
            try
            {
                var result = await _dbcontext.SpecialPermits.ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
            }

        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _dbcontext.SpecialPermits.FindAsync(id);
            if (result == null)
            {
                return NotFound(new { Status = StatusCodes.Status404NotFound, Message = "Success", Data = result, IsError = false });
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result, IsError = false });
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<SpecialPermit>>> Gets([FromQuery] PagingData pagingData)
        {
            List<SpecialPermit> result = new List<SpecialPermit>();
            var response = new ResponsePaging<List<SpecialPermit>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalData = 0;
                IQueryable<SpecialPermit> specialPermitQuery = _dbcontext.SpecialPermits;
                IQueryable<RequestApproval> requestQuery = _dbcontext.RequestApprovals;
                IQueryable<Workflow> workflowQuery = _dbcontext.Workflows;
                IQueryable<Roles> roleQuery = _dbcontext.Roles;

                specialPermitQuery = from sp in specialPermitQuery
                                     join ra in requestQuery on sp.ReqId equals ra.ReqId
                                     join w in workflowQuery on ra.WorkflowId equals w.Id
                                     join r in roleQuery on w.RoleId equals r.Id
                                     where ra.IsCurrentDocument == true
                                     select new SpecialPermit
                                     {
                                         Id = sp.Id,
                                         ActivityType = sp.ActivityType,
                                         IssueDate = sp.IssueDate,
                                         Department = sp.Department,
                                         ResponsiblePersonNik = sp.ResponsiblePersonNik,
                                         ResponsiblePersonName = sp.ResponsiblePersonName,
                                         PjoNik = sp.PjoNik,
                                         PjoName = sp.PjoName,
                                         WorkflowId = ra.WorkflowId,
                                         WorkflowName = w.WorkflowName,
                                         LevelApproval = ra.LevelApproval,
                                         RoleId = w.RoleId,
                                         RoleName = r.RoleName,
                                     };
                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    totalData = await _dbcontext.SpecialPermits
                        .Where(c => c.Department!.ToLower().Contains(pagingData.Search) 
                        || c.InspectorName!.ToLower().Contains(pagingData.Search)
                        || c.ImplementingContractor!.ToLower().Contains(pagingData.Search) 
                        || c.Department.ToLower().Contains(pagingData.Search)
                        || c.InspectorName.ToLower().Contains(pagingData.Search)
                        || c.ApplicantName!.ToLower().Contains(pagingData.Search)
                        || c.ResponsiblePersonName!.ToLower().Contains(pagingData.Search))
                        .CountAsync();
                    result = await _dbcontext.SpecialPermits
                        .Where(c => c.Department!.ToLower().Contains(pagingData.Search)
                        || c.InspectorName!.ToLower().Contains(pagingData.Search)
                        || c.ImplementingContractor!.ToLower().Contains(pagingData.Search)
                        || c.Department.ToLower().Contains(pagingData.Search)
                        || c.InspectorName.ToLower().Contains(pagingData.Search)
                        || c.ApplicantName!.ToLower().Contains(pagingData.Search)
                        || c.ResponsiblePersonName!.ToLower().Contains(pagingData.Search))
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }
                else
                {
                    totalData = await _dbcontext.SpecialPermits.CountAsync();
                    result = await _dbcontext.SpecialPermits
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .OrderByDescending(o => o.IssueDate).ThenByDescending(o => o.IssueTime)
                        .ToListAsync();
                }

                response = new ResponsePaging<List<SpecialPermit>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalData,
                    RecordsFiltered = totalData,
                    Data = result,
                    IsError = false
                };
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<SpecialPermit>>
                {
                    Draw = pagingData.Draw,
                    Message = ex.Message,
                    IsError = true,
                };
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("form/get/{id}")]
        public async Task<IActionResult> GetForm(string id)
        {
            try
            {
                var sp = await _dbcontext.SpecialPermits.FindAsync(id);
                var questions = await _dbcontext.RequirementsJobQuetions.Where(o => o.ActivityType == sp.ActivityType).ToListAsync();
                var answers = await _dbcontext.RequirementsJobAnswers.Where(o => o.SpecialPermitId == id).ToListAsync();
                var docs = await _dbcontext.SpecialPermitDocs.Where(o => o.SpecialPermitId == id).ToListAsync();
                docs.ForEach(o => {
                    o.FilePath = o.FilePath!.Replace("\\", "~");
                });
                return Ok(new { 
                    Status = StatusCodes.Status200OK, 
                    Message = "success", 
                    Data = new SpecialPermitMapper
                    {
                        SpecialPermit = sp,
                        Questions = questions,
                        Answers = answers,
                        SpecialPermitDocs = docs,
                    }, 
                    IsError = false
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
                throw;
            }
        }


        [Authorize]
        [HttpGet("question/gets")]
        /*public async Task<ActionResult<IEnumerable<RequirementsJobQuetion>>> GetQuestionAll([FromQuery] PagingData pagingData)
        {
            var items = await _dbcontext.RequirementsJobQuetions.Where(o => o.ItemType == "main").ToListAsync();
            if (!string.IsNullOrEmpty(pagingData.Search))
            {
                items = items.Where(o => o.ActivityType == pagingData.Search).ToList();
            }
            items = items.OrderBy(o => o.ActivityType).ThenBy(o => o.Nomor).ThenBy(o => o.Id).ToList();
            foreach (var item in items)
            {
                var subItems = await _dbcontext.RequirementsJobQuetions
                    .Where(o => o.ItemType == "child" && o.RefId == item.Id)
                    .ToListAsync();

                item.SubItemChecked = subItems!;
            }
            return Ok(items);
        }*/

        // cara lebih efisien
        public async Task<ActionResult<IEnumerable<RequirementsJobQuetion>>> GetQuestionAll([FromQuery] PagingData pagingData)
        {
            // Ambil semua item main
            var mainItems = await _dbcontext.RequirementsJobQuetions
                .Where(o => o.ItemType == "main")
                .ToListAsync();

            // Filter jika ada search
            if (!string.IsNullOrEmpty(pagingData.Search))
            {
                mainItems = mainItems
                    .Where(o => o.ActivityType == pagingData.Search)
                    .ToList();
            }

            // Ambil semua child sekaligus
            var childItems = await _dbcontext.RequirementsJobQuetions
                .Where(o => o.ItemType == "child").OrderBy(o => o.ActivityType).ThenBy(o => o.Nomor)
                .ToListAsync();

            // Grouping child berdasarkan RefId
            var groupedChildren = childItems
                .GroupBy(c => c.RefId)
                .ToDictionary(g => g.Key!.Value, g => g.ToList());

            // Assign SubItemChecked ke masing-masing main
            foreach (var item in mainItems)
            {
                if (groupedChildren.ContainsKey(item.Id))
                {
                    item.SubItemChecked = groupedChildren[item.Id]!;
                }
                else
                {
                    item.SubItemChecked = new List<RequirementsJobQuetion?>();
                }
            }

            // Urutkan seperti sebelumnya
            mainItems = mainItems
                .OrderBy(o => o.ActivityType)
                .ThenBy(o => o.Nomor)
                .ThenBy(o => o.Id)
                .ToList();

            return Ok(mainItems);
        }

        // GET: api/RequirementsJobQuetion/5
        [HttpGet("question/get/{id}")]
        public async Task<ActionResult<RequirementsJobQuetion>> GetQuestionById(long id)
        {
            var item = await _dbcontext.RequirementsJobQuetions.FindAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SpecialPermitMapper param)
        {
            if (param == null || param.SpecialPermit == null)
                return BadRequest("Data tidak boleh kosong.");

            using var transaction = await _dbcontext.Database.BeginTransactionAsync(); // memulai transaksi database dalam blok

            try
            {
                ResponseData<SpecialPermitMapper> responseData = new ResponseData<SpecialPermitMapper>();

                string reqId = "";
                string module = CoreApp.Models.Module.SPECIAL_PERMIT;
                string tipe = "0";//CoreApp.Models.TipePengajuan.GetValue(param.TipePengajuan!);
                string find = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}";

                // === 1. Simpan atau Update SpecialPermit ===
                if (param.SpecialPermit!.IsNew == true)
                {
                    // mengambil nomor terakhir
                    var cariNomor = _dbcontext.SpecialPermits.Where(o => o.ReqId!.Contains(find)).OrderByDescending(f => f.ReqId).FirstOrDefaultAsync().Result;
                    if (cariNomor == null)
                    {
                        reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}0001";
                    }
                    else
                    {
                        int no = int.Parse(cariNomor.ReqId!.Substring(cariNomor.ReqId.ToString().Length - 4)) + 1;
                        reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}{no.ToString("D4")}"; ;
                    }

                    // insert to Permit
                    param.SpecialPermit!.ReqId = reqId;
                    param.SpecialPermit.Status = StatusApproval.DRAFT;
                    param.SpecialPermit.CreatedAt = DateTime.Now;
                    param.SpecialPermit.CreatedBy = param.SpecialPermit.EmployeeId;

                    _dbcontext.SpecialPermits.Add(param.SpecialPermit!);
                    await _dbcontext.SaveChangesAsync();
                }
                else
                {
                    _dbcontext.Entry(param.SpecialPermit).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();
                }

                // === 2. Simpan/Update List RequirementsJobAnswer ===
                if (param.Answers != null)
                {
                    var permitId = param.SpecialPermit.Id;

                    // Ambil data eksisting dari DB
                    var existingAnswers = await _dbcontext.RequirementsJobAnswers
                        .Where(a => a.SpecialPermitId == permitId && a.DeletedAt == null)
                        .ToListAsync();

                    var incoming = param.Answers;
                    var existingDict = existingAnswers.ToDictionary(a => a.Id);

                    var incomingIds = incoming.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();

                    foreach (var answer in incoming)
                    {
                        answer.ReqId = param.SpecialPermit.ReqId;
                        answer.SpecialPermitId = permitId;
                        //answer.UpdatedAt = DateTime.UtcNow;

                        if (answer.Id == 0 || answer.Id == null)
                        {
                            answer.CreatedAt = DateTime.UtcNow;
                            _dbcontext.RequirementsJobAnswers.Add(answer);
                        }
                        else if (existingDict.ContainsKey(answer.Id))
                        {
                            var existing = existingDict[answer.Id];

                            existing.QuestionId = answer.QuestionId;
                            existing.EmployeeId = answer.EmployeeId;
                            existing.MultipleChoiceAnswer = answer.MultipleChoiceAnswer;
                            existing.TextAnswer = answer.TextAnswer;
                            existing.ValueSubitem = answer.ValueSubitem;
                            existing.UnitSubitem = answer.UnitSubitem;
                            existing.DurationSubitem = answer.DurationSubitem;
                            // existing.UpdatedAt = answer.UpdatedAt;
                            existing.UpdatedAt = DateTime.UtcNow;

                            _dbcontext.RequirementsJobAnswers.Update(existing);
                        }
                    }

                    /*// Soft delete untuk jawaban yang dihapus dari UI
                    var toDelete = existingAnswers.Where(e => !incomingIds.Contains(e.Id)).ToList();
                    foreach (var deleted in toDelete)
                    {
                        deleted.DeletedAt = DateTime.UtcNow;
                        _dbcontext.RequirementsJobAnswers.Update(deleted);
                    }*/

                    // === Hard delete yang tidak dikirim dari UI ===
                    var toDelete = existingAnswers.Where(x => !incomingIds.Contains(x.Id)).ToList();
                    if (toDelete.Count > 0)
                    {
                        _dbcontext.RequirementsJobAnswers.RemoveRange(toDelete);
                    }

                    await _dbcontext.SaveChangesAsync();
                }

                await transaction.CommitAsync(); // menyimpan semua transaki

                responseData.Status = StatusCodes.Status200OK;
                responseData.Message = "success";
                responseData.Data = (SpecialPermitMapper) CreatedAtAction(nameof(Get), new { id = param.SpecialPermit.Id }, param).Value!;
                responseData.IsError = false;
                return Ok(responseData);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // membatalkan semua transaksi yang sudah masuk menghindari data jadi tidak konsisten / setengah jalan
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
                throw;
            }
        }

        [HttpPost("save-sp")]
        public async Task<IActionResult> SaveSP([FromBody] SpecialPermitMapper param)
        {
            ResponseData<object> responseData = new ResponseData<object>();
            try
            {
                string reqId = "";
                string module = CoreApp.Models.Module.SPECIAL_PERMIT;
                string tipe = "00";//CoreApp.Models.TipePengajuan.GetValue(param.TipePengajuan!);
                string find = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}";

                if (param.SpecialPermit!.IsNew == true)
                {
                    // mengambil nomor terakhir
                    var cariNomor = _dbcontext.SpecialPermits.Where(o => o.ReqId!.Contains(find)).OrderByDescending(f => f.ReqId).FirstOrDefaultAsync().Result;
                    if (cariNomor == null)
                    {
                        reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}0001";
                    }
                    else
                    {
                        int no = int.Parse(cariNomor.ReqId!.Substring(cariNomor.ReqId.ToString().Length - 4)) + 1;
                        reqId = $"{module}{tipe}{DateTime.Now.Year.ToString().Substring(2)}{DateTime.Now.Month.ToString("D2")}{no.ToString("D4")}"; ;
                    }

                    // insert to Permit
                    param.SpecialPermit!.ReqId = reqId;
                    param.SpecialPermit.Status = StatusApproval.DRAFT;

                    _dbcontext.SpecialPermits.Add(param.SpecialPermit!);
                    await _dbcontext.SaveChangesAsync();
                } else
                {
                    _dbcontext.Entry(param.SpecialPermit).State = EntityState.Modified;
                    await _dbcontext.SaveChangesAsync();
                }

                responseData.Status = StatusCodes.Status200OK;
                responseData.Message = "success";
                responseData.Data = CreatedAtAction(nameof(Get), new { id = param.SpecialPermit.Id }, param).Value!;
                responseData.IsError = false;
                // return Ok(new { Status = StatusCodes.Status200OK, Message = "success", Data = CreatedAtAction(nameof(Get), new { id = param.Id }, param), IsError = false });
                 return Ok(responseData);
                //return CreatedAtAction(nameof(Get), new { id = param.Id }, param);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
                throw;
            }
        }

        [HttpPost("update-sp")]
        public async Task<IActionResult> UpdateSP([FromBody] SpecialPermitMapper param)
        {
            ResponseData<object> responseData = new ResponseData<object>();
            try
            {
                _dbcontext.Entry(param.SpecialPermit!).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                responseData.Status = StatusCodes.Status200OK;
                responseData.Message = "success";
                responseData.Data = param;
                responseData.IsError= false;
                return Ok(responseData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, IsError = true });
                throw;
            }
        }
    }
}
