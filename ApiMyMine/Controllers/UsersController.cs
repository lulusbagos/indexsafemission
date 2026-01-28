using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Models;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;
        public UsersController(AppDbContext context, IConfiguration configuration)
        {
            _dbcontext = context;
            _config = configuration;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Users>>> Gets()
        {
            //return Ok(await _dbcontext.Users.ToListAsync());
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = await _dbcontext.Users.ToListAsync() });
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Users>>> Gets([FromQuery] PagingData pagingData)
        {
            try
            {
                var response = new ResponsePaging<List<UserRoleDto>>();
                if (pagingData.PageNumber <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalData = 0;
                var users = from u in _dbcontext.Users
                        join ur in _dbcontext.UserRoles on u.Id equals ur.UserId
                        join r in _dbcontext.Roles on ur.RoleId equals r.Id
                        join w in _dbcontext.Workflows on ur.RoleId equals w.RoleId
                        select new UserRoleDto
                        {
                            Id = u.Id,
                            EmployeeId = u.EmployeeId,
                            FullName = u.FullName,
                            Email = u.Email,
                            Department = u.Department,
                            CompanyName = u.CompanyName,
                            RoleName = r.RoleName,
                            WorkflowId = w.Id,
                            WorkflowName = w.WorkflowName,
                            ModuleId = w.ModuleId,
                            ModuleName = w.ModuleName,
                        };

                // Jika ada pencarian
                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    users = users.Where(o => o.EmployeeId!.Contains(pagingData.Search)
                        || o.FullName.ToLower().Contains(pagingData.Search.ToLower())
                        || o.Department!.ToLower().Contains(pagingData.Search.ToLower())
                        || o.CompanyName!.ToLower().Contains(pagingData.Search.ToLower())
                        || o.RoleName!.ToLower().Contains(pagingData.Search.ToLower()));
                }

                totalData = await users.CountAsync();

                var results = await users
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                    .Take(pagingData.PageSize)
                    .OrderBy(o => o.CompanyName)
                    .ThenBy(o => o.Department)
                    .ToListAsync();

                // Mengemas data paging
                response = new ResponsePaging<List<UserRoleDto>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalData,
                    RecordsFiltered = totalData,
                    Data = results,
                };

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("gets/role/{id}")]
        public async Task<ActionResult<List<UserRole>>> GetsRole(int id) {
            var response = await _dbcontext.UserRoles.Where(o => o.UserId == id).ToListAsync();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Users>> GetUser(int id)
        {
            var user = await _dbcontext.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            // return Ok(user);
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = user });
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Users>> Create([FromBody] Users request)
        {
            var user = new Users
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password), // Encrypt password
                EmployeeId = request.EmployeeId,
                RoleId = request.RoleId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _dbcontext.Users.Add(user);
            await _dbcontext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Users request)
        {
            var user = await _dbcontext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.FullName = request.FullName;
            user.Email = request.Email;
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(request.Password); // Encrypt password
            }
            user.EmployeeId = request.EmployeeId;
            user.RoleId = request.RoleId;
            user.UpdatedAt = DateTime.UtcNow;

            _dbcontext.Entry(user).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = user });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _dbcontext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _dbcontext.Users.Remove(user);
            await _dbcontext.SaveChangesAsync();

            // return NoContent();
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = user });
        }

        [HttpPost("profile/photo/change")]
        public async Task<IActionResult> ChangePhotoProfile([FromForm] string data, [FromForm] IFormFile file)
        {
            DateTime dateTime = DateTime.Now;
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // Parse JSON "data" untuk mendapatkan NIK, Nama, dan Code
            Users param = new Users();
            try
            {
                param = JsonConvert.DeserializeObject<Users>(data)!;
                if (param == null)
                {
                    return BadRequest("Invalid data format.");
                }
            }
            catch (Exception)
            {
                return BadRequest("Invalid JSON format.");
            }

            var user = await _dbcontext.Users.FindAsync(param.Id);
            if (user == null)
            {
                return NotFound();
            }

            string fileStorageOptions = _config.GetSection("FileStorage:Path").Value!;
            string fileExt = Path.GetExtension(file.FileName) != "" ? Path.GetExtension(file.FileName) : ".png";
            string filename = $"{user.EmployeeId}-{user.FullName ?? "NO_NAME"}{fileExt}";
            // Tentukan path untuk menyimpan file
            var filePath = Path.Combine(fileStorageOptions!, "PROFILE", "AVATAR", filename);
            // Mengambil direktori path tanpa nama file
            var directoryPath = Path.GetDirectoryName(filePath);

            // Pastikan folder tujuan ada
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath!);
            }

            // Simpan file ke hardisk
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                user.ProfilePhoto = filePath;

                _dbcontext.Entry(user).State = EntityState.Modified;
                await _dbcontext.SaveChangesAsync();

                return Ok(new ResponseData<Users> { Data = user, Message = "File uploaded successfully.", Status = StatusCodes.Status200OK });
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseData<Users> { Message = $"{ex.Message}, {ex.InnerException}", Status = StatusCodes.Status400BadRequest });
                throw;
            }
        }
    }
}
