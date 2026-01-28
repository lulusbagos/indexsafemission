using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using RestSharp;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public AuthController(AppDbContext context, OneDbContext oneDbcontext, IConfiguration configuration)
        {
            _dbcontext = context;
            _config = configuration;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var user = await _dbcontext.Users.Where(x => x.Email == loginRequest.Email || x.EmployeeId == loginRequest.Email).FirstOrDefaultAsync();
                // var userRoles = await _dbcontext.UserRoles.Where(x => x.UserId == user.Id).ToListAsync();
                // var userAccess = await _dbcontext.UserAccesses.Where(x => x.UserId == user.Id).ToListAsync();

                if (user != null && BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password))
                {
                    var userRoles = await (from ur in _dbcontext.UserRoles
                        join r in _dbcontext.Roles on ur.RoleId equals r.Id
                        where ur.UserId == user.Id
                        select new UserRole
                        {
                            Id = ur.Id,
                            UserId = ur.UserId,
                            RoleId = ur.RoleId,
                            RoleName = r.RoleName! // Ambil RoleName dari tabel tb_role
                        }).OrderBy(o => o.Id).ToListAsync();
                    var userAccess = await (from ur in _dbcontext.UserAccesses
                        join r in _dbcontext.Companies on ur.CompanyId equals r.Id
                        where ur.UserId == user.Id
                        select new UserAccess
                        {
                            Id = ur.Id,
                            UserId = ur.UserId,
                            CompanyId = ur.CompanyId,
                            CompanyName = r.CompanyName, // Ambil RoleName dari tabel tb_role
                            CompanyCode = r.Code,
                            DepartmentId = user!.DepartmentId,
                        }).ToListAsync();
                    
                    var token = GenerateToken2(user);
                    return Ok( new { 
                        Status = StatusCodes.Status200OK,
                        Message = "Success",
                        Data = new UserSession { 
                            Users = user,
                            Roles = userRoles,
                            Accesses = userAccess,
                            ActiveRoleId = userRoles.First().RoleId,
                            ActiveRoleName = userRoles.Find(x => x.Id == userRoles.First().Id)!.RoleName ?? null,
                            ActiveCompanyId = userAccess.First().CompanyId,
                            ActiveDepartmentId = userAccess.First().DepartmentId,
                        },
                        Token = token 
                    });
                }
                else
                {
                    return Unauthorized();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        // token masih bisa dibobol oleh pihak yang tidak dijinkan
        private string GenerateToken(Users users)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]!);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, users.Id.ToString()),
                    new Claim(ClaimTypes.Email, users.Email!),
                    new Claim(ClaimTypes.NameIdentifier, users.FullName!),
                    new Claim("role", users.RoleId.ToString()!)
                }),
                Expires = DateTime.UtcNow.AddDays(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token); // Return the JWT token
        }

        // agar lebih aman, token harus memiliki validasi Issuer dan validasi Audience untuk menghindari token bisa dibuat oleh pihak yang tidak sah
        private string GenerateToken2(Users userLogin)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[] {
                new Claim(JwtRegisteredClaimNames.Name, userLogin.FullName!),
                new Claim(JwtRegisteredClaimNames.Email, userLogin.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                _config["jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost]
        [Route("password/change")]
        public async Task<ActionResult> ChangePassword([FromBody] UserRequestDto request)
        {
            try
            {
                // Cari user berdasarkan email
                var user = await _dbcontext.Users.Where(u => u.EmployeeId == request.EmployeeId).FirstOrDefaultAsync();

                if (user == null)
                {
                    return NotFound(new { Message = "User Not Found" });
                }

                // Verifikasi password lama
                if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.Password))
                {
                    return BadRequest(new { Message = "Old password is incorrect." });
                }

                // Hash password baru
                string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

                // Update password
                user.DecriptPassword = request.NewPassword;
                user.Password = newHashedPassword;
                user.UpdatedAt = DateTime.Now;
                user.IsDefault = false;

                _dbcontext.Users.Update(user);
                await _dbcontext.SaveChangesAsync();

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Password has been changed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = "There is error.", error = ex.Message });
            }
        }
    }
}
