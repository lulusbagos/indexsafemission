using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Helper;
using CoreApp.Models;
using CoreApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Org.BouncyCastle.Asn1.Ocsp;

//using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private readonly HanomanDbContext _hanomanDbContext;
        private readonly OneDbContext _oneDbContext;
        private readonly OneDbDaerahContext _oneDbDaerahContext;
        private readonly FtpService _ftpService;
        private IConfiguration _config;

        public EmployeeController(HanomanDbContext hanomanContext, OneDbContext oneDbContext, OneDbDaerahContext oneDbDaerahContext, AppDbContext appDbContext, IConfiguration configuration)
        {
            _dbcontext = appDbContext;
            _oneDbContext = oneDbContext;
            _oneDbDaerahContext = oneDbDaerahContext;
            _hanomanDbContext = hanomanContext;
            _ftpService = new FtpService(configuration);
            _config = configuration;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Gets()
        {
            try
            {
                //var result = _oneDbContext.Karyawans.ToList();
                var result = await (from p in _oneDbContext.Personals
                                           join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                           join r in _oneDbContext.Religions on p.IdAgama equals r.IdAgama
                                           //join d in _oneDbContext.Departments on e.IdDepart equals d.Id
                                           //join l in _oneDbContext.Levels on e.IdLevel equals l.IdLevel
                                           //join pos in _oneDbContext.Positions on e.IdPosisi equals pos.IdPosisi
                                           join poh in _oneDbContext.POHs on e.IdPoh equals poh.IdPoh
                                           //join edu in _oneDbContext.Educations on p.IdPendidikan equals edu.IdPendidikan
                                           join m in _oneDbContext.MaritalStatuses on p.IdStatNikah equals m.IdStatusNikah
                                           join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                           //join a in _oneDbContext.Addresses on p.IdPersonal equals a.IdPersonal
                                           from d in _oneDbContext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                           from lvl in _oneDbContext.Levels.Where(a => a.IdLevel == e.IdLevel).DefaultIfEmpty() // LEFT JOIN
                                           from pos in _oneDbContext.Positions.Where(a => a.IdPosisi == e.IdPosisi).DefaultIfEmpty() // LEFT JOIN
                                           from edu in _oneDbContext.Educations.Where(a => a.IdPendidikan == p.IdPendidikan).DefaultIfEmpty() // LEFT JOIN
                                           from a in _oneDbContext.Addresses.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                           from ena in _oneDbContext.EmployeeNonActives.Where(a => a.IdKary == e.IdKary).DefaultIfEmpty() // LEFT JOIN
                                           from ec in _oneDbContext.EmergencyCalls.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                           where d.IdPerusahaan == e.IdMPerusahaan
                                           && lvl.IdPerusahaan == e.IdMPerusahaan
                                           && pos.IdPerusahaan == e.IdMPerusahaan
                                           && c.IdPerusahaan == e.IdMPerusahaan
                                           && a.Provinsi != "0"
                                           select new EmployeeDto
                                           {
                                               Id = e.IdKary,
                                               PersonalId = p.IdPersonal,
                                               EmployeeId = e.NoNik,
                                               FullName = p.NamaLengkap,
                                               AliasName = p.NamaAlias,
                                               ReligionId = p.IdAgama,
                                               ReligionName = r.NamaAgama,
                                               BirthDate = p.TglLahir,
                                               BirthPlace = p.TmpLahir,
                                               Gender = p.Jk,
                                               MaritalStatusId = p.IdStatNikah,
                                               MaritalStatusName = m.NamaStatusNikah,
                                               KTP = p.NoKtp,
                                               AddressName = a.Alamat,
                                               ProvinceId = a.Provinsi,
                                               Phone1 = p.Hp1,
                                               Phone2 = p.Hp2,
                                               EmergencyPhone = ec.HpEc,
                                               EmergencyPhoneName = ec.NamaEc,
                                               PrivateEmail = p.EmailPribadi,
                                               OfficeEmail = e.EmailKantor,
                                               EducationId = p.IdPendidikan,
                                               EducationLevel = edu.NamaPendidikan,
                                               SchoolName = p.NamaSekolah,
                                               Faculty = p.Fakultas,
                                               Major = p.Jurusan,
                                               Citizenship = p.WargaNegara,
                                               FatherName = p.NamaAyah,
                                               MotherName = p.NamaIbu,
                                               DepartmentId = e.IdDepart,
                                               CompanyId = e.IdMPerusahaan,
                                               CompanyName = c.NamaPerusahaan,
                                               DepartmentName = d.NamaDepartemen,
                                               LevelId = e.IdLevel,
                                               LevelName = lvl.NamaLevel,
                                               PositionId = e.IdPosisi,
                                               PositionName = pos.NamaPosisi,
                                               DoH = e.Doh,
                                               PoHId = e.IdPoh,
                                               PoHName = poh.NamaPoh,
                                               ActiveDate = e.TglAktif,
                                               NonActiveDate = ena.TglNonaktif,
                                               NonActiveDescription = ena.KetNonaktif,
                                           }).ToListAsync();

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("get/{nik}")]
        public async Task<IActionResult> GetsByNik(string nik)
        {
            try
            {
                var result = await _hanomanDbContext.Karyawans.Where(o => o.NoNik == nik).FirstOrDefaultAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/{id}")]        
        public async Task<IActionResult> GetsByNikList(int id)
        {
            try
            {
                //var result = _hanomanDbContext.Karyawans.Where(o => o.NoNik.Contains(nik)).ToList();
                var result = await(from p in _oneDbContext.Personals
                                    join emp in _oneDbContext.Employees on p.IdPersonal equals emp.IdPersonal
                                    from r in _oneDbContext.Religions.Where(o => o.IdAgama == p.IdAgama).DefaultIfEmpty()
                                   from poh in _oneDbContext.POHs.Where(o => o.IdPoh == emp.IdPoh).DefaultIfEmpty()
                                    from m in _oneDbContext.MaritalStatuses.Where(o =>o.IdStatusNikah == p.IdStatNikah).DefaultIfEmpty() // LEFT JOIN
                                    from mainComp in _oneDbContext.MPerusahaans.Where(o => o.IdPerusahaan == emp.IdMPerusahaan).DefaultIfEmpty()
                                    from c in _oneDbContext.Perusahaans.Where(o => o.IdPerusahaan == mainComp.IdPerusahaan).DefaultIfEmpty()
                                   from d in _oneDbContext.Departments.Where(a => a.Id == emp.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                    from lvl in _oneDbContext.Levels.Where(a => a.IdLevel == emp.IdLevel).DefaultIfEmpty() // LEFT JOIN
                                    from pos in _oneDbContext.Positions.Where(a => a.IdPosisi == emp.IdPosisi).DefaultIfEmpty() // LEFT JOIN
                                    from edu in _oneDbContext.Educations.Where(a => a.IdPendidikan == p.IdPendidikan).DefaultIfEmpty() // LEFT JOIN
                                    from addr in _oneDbContext.Addresses.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                    from ena in _oneDbContext.EmployeeNonActives.Where(a => a.IdKary == emp.IdKary).DefaultIfEmpty() // LEFT JOIN
                                    from ec in _oneDbContext.EmergencyCalls.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                   where emp.IdPersonal == id
                                   /*d.IdPerusahaan == emp.IdMPerusahaan
                                   && lvl.IdPerusahaan == emp.IdMPerusahaan
                                   && pos.IdPerusahaan == emp.IdMPerusahaan*/
                                   && emp.IdMPerusahaan == emp.IdMPerusahaan
                                   && c.IdPerusahaan == mainComp.IdPerusahaan
                                   && addr.Provinsi != "0"
                                   select new EmployeeDto
                                   {
                                       Id = emp.IdKary,
                                       PersonalId = p.IdPersonal,
                                       EmployeeId = emp.NoNik,
                                       FullName = p.NamaLengkap,
                                       AliasName = p.NamaAlias,
                                       ReligionId = p.IdAgama,
                                       //ReligionName = r.NamaAgama,
                                       BirthDate = p.TglLahir,
                                       BirthPlace = p.TmpLahir,
                                       Gender = p.Jk,
                                       MaritalStatusId = p.IdStatNikah,
                                       MaritalStatusName = m.NamaStatusNikah,
                                       KTP = p.NoKtp,
                                       AddressName = addr.Alamat,
                                       ProvinceId = addr.Provinsi,
                                       ProvinceName = "",
                                       CityId = addr.Kabupaten,
                                       CityName = "",
                                       DistrictId = addr.Kecamatan,
                                       DistrictName = "",
                                       VillageId = addr.Kelurahan,
                                       VIllageName = "",
                                       Phone1 = p.Hp1,
                                       Phone2 = p.Hp2,
                                       EmergencyPhone = ec.HpEc,
                                       EmergencyPhoneName = ec.NamaEc,
                                       EmergencyRelation = ec.RelasiEc,
                                       PrivateEmail = p.EmailPribadi,
                                       OfficeEmail = emp.EmailKantor,
                                       EducationId = p.IdPendidikan,
                                       EducationLevel = edu.NamaPendidikan,
                                       SchoolName = p.NamaSekolah,
                                       Faculty = p.Fakultas,
                                       Major = p.Jurusan,
                                       Citizenship = p.WargaNegara,
                                       FatherName = p.NamaAyah,
                                       MotherName = p.NamaIbu,
                                       DepartmentId = emp.IdDepart,
                                       CompanyMainId = emp.IdMPerusahaan,
                                       CompanyId = mainComp.IdPerusahaan,
                                       CompanyName = c.NamaPerusahaan,
                                       DepartmentName = d.NamaDepartemen,
                                       LevelId = emp.IdLevel,
                                       LevelName = lvl.NamaLevel,
                                       PositionId = emp.IdPosisi,
                                       PositionName = pos.NamaPosisi,
                                       DoH = emp.Doh,
                                       PoHId = emp.IdPoh,
                                       PoHName = poh.NamaPoh,
                                       ActiveDate = emp.TglAktif,
                                       NonActiveDate = ena.TglNonaktif,
                                       NonActiveDescription = ena.KetNonaktif,
                                       PhotoFile = p.UrlPendukung,
                                       PhotoFilename = "/home/onedb_kary/foto/" + mainComp.IdPerusahaan + "/" + emp.UrlFoto,
                                   }).ToListAsync();
                if (result.Count == 0)
                {
                    return NotFound();
                }

                foreach (var item in result)
                {
                    var prov = await _oneDbDaerahContext.Provinces.Where(o => o.Id == item.ProvinceId).FirstOrDefaultAsync();
                    if (prov != null)
                    {
                        item.ProvinceName = prov!.Name;
                    }
                    var city = await _oneDbDaerahContext.Regencies.Where(o => o.Id == item.CityId).FirstOrDefaultAsync();
                    if (city != null)
                    {
                        item.CityName = city != null ? city!.Name : "";
                    }
                    var dist = await _oneDbDaerahContext.Districts.Where(o => o.Id == item.DistrictId).FirstOrDefaultAsync();
                    if (dist != null)
                    {
                        item.DistrictName = dist != null ? dist!.Name : "";
                    }
                    var v = await _oneDbDaerahContext.Villages.Where(o => o.Id == item.VillageId).FirstOrDefaultAsync();
                    if (v != null)
                    {
                        item.VIllageName = v != null ? v!.Name : "";
                    }

                    string pathPhoto1 = item.PhotoFile!;
                    //string pathPhoto2 = $"/home/onedb_kary/karyawan/{vw!.IdMPerusahaan}/{responseOneDb.PhotoFilename}";
                    string pathPhoto2 = $"/home/onedb_kary/karyawan/{EncryptionHelper.ToMD5(item.PersonalId.ToString())}/{item.PhotoFilename}";

                    item.PhotoFile = await _ftpService.FileExistsAsync(pathPhoto1) ? pathPhoto1 :
                                  await _ftpService.FileExistsAsync(pathPhoto2) ? pathPhoto2 : "NOT_FOUND";
                }

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/find/{search}")]
        public async Task<ActionResult<List<Karyawan>>> FindBy(string search)
        {
            try
            {
                var response = await _hanomanDbContext.Karyawans.Where(o => o.NoNik!.Contains(search) || o.NamaLengkap!.ToLower().Contains(search.ToLower())).ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
            
        }

        [Authorize]
        [HttpPost("gets/find")]
        public async Task<IActionResult> FindEmployee([FromBody] ParameterSearch param)
        {
            try
            {
                /*var response = await _hanomanDbContext.Karyawans.Where(o => (o.NoNik.Contains(param.StringFind!) || o.NamaLengkap.ToLower().Contains(param.StringFind!))).ToListAsync();
                response = response.Where(o => o.Depart == param.DepartmentName).ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });*/
                /*var response = await (from p in _oneDbContext.Personals
                                      join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                      from d in _oneDbContext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                      where p.NamaLengkap!.ToLower().Contains(param.StringFind!.ToLower()) || e.NoNik.ToLower().Contains(param.StringFind.ToLower())
                                      select new EmployeeDto
                                      {
                                          EmployeeId = e.NoNik,
                                          FullName = p.NamaLengkap,
                                          DepartmentId = e.IdDepart,
                                          DepartmentName = d.NamaDepartemen!.ToUpper(),
                                          CompanyId = e.IdMPerusahaan
                                      }).ToListAsync();*/
                var result = await (
                    from tp in _oneDbContext.Personals
                    join tk in _oneDbContext.Employees on tp.IdPersonal equals tk.IdPersonal
                    join tmp in _oneDbContext.MPerusahaans on tk.IdMPerusahaan equals tmp.IdMPerusahaan
                    join tp2 in _oneDbContext.Perusahaans.Where(o => o.IdPerusahaan == param.CompanyId) on tmp.IdPerusahaan equals tp2.IdPerusahaan
                    from d in _oneDbContext.Departments.Where(a => a.Id == tk.IdDepart).DefaultIfEmpty() // LEFT JOIN
                    where tp.NamaLengkap!.ToLower().Contains(param.StringFind!.ToLower()) || tk.NoNik.ToLower().Contains(param.StringFind.ToLower())
                    //&& tp2.IdPerusahaan == param.CompanyId
                    select new EmployeeDto
                    {
                        PersonalId = tp.IdPersonal,
                        EmployeeId = tk.NoNik,
                        FullName = tp.NamaLengkap,
                        CompanyId = tp2.IdPerusahaan,
                        CompanyName = tp2.NamaPerusahaan,
                        DepartmentId = tk.IdDepart,
                        DepartmentName = d.NamaDepartemen!.ToUpper(),
                    }
                ).ToListAsync();
                List<int> mainContractor = new List<int> {1, 3, 4, 5 };
                if (param.CompanyId.HasValue && mainContractor.Contains(param.CompanyId.Value))
                {
                    //result = result.Where(o => o.NamaDepartemen == param.DepartmentName).ToList();
                    result = result.Where(o => o.DepartmentId == param.DepartmentId).ToList();
                }
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/by/company/{company}")]
        public IActionResult GetsByCompany(string company)
        {
            try
            {
                var result = _hanomanDbContext.Karyawans.Where(c => c.NamaPerusahaan == company).ToList();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("get/card/{nik}")]
        public async Task<IActionResult> GetCard(string nik)
        {
            string qrCodeFront = string.Empty;
            string qrCodeBack = string.Empty;
            try
            {
                //var karyawan = await _oneDbContext.Karyawans.FindAsync(nik);
                /*var result = (from k in _hanomanDbContext.Karyawans
                               join p in _hanomanDbContext.Perusahaans on k.NamaPerusahaan equals p.NamaPerusahaan
                               where k.NoNik == nik
                               select new
                               {
                                   Karyawan = k,
                                   Perusahaan = p
                               }).FirstOrDefault();*/
                var result = (from p in _oneDbContext.Personals
                              join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                              join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                              where e.NoNik == nik
                              select new
                              {
                                  Personal = p,
                                  Karyawan = e,
                                  Perusahaan = c
                              }).FirstOrDefault();
                //string key = "youaremyangelinmyheart99";  // Key harus 24 karakter untuk AES-192
                string key = "youaremyangel123"; // Key harus 16 karakter
                string iv = "1234567890123456";  // IV harus 16 karakter
                qrCodeFront = string.Concat(result!.Perusahaan.IdPerusahaan, result.Personal.TglLahir?.ToString("yyyyMMdd"), result.Karyawan.Doh?.ToString("ddMMyyyy"), result.Personal.NamaLengkap!.Substring(0,3));
                result!.Karyawan.QrCodeFront = qrCodeFront;//EncryptionHelper.Encrypt(qr, key, iv);
                
                var result2 = await _dbcontext.EmployeeCards.Where(o => o.Nik == nik).FirstOrDefaultAsync();
                var permit = await _dbcontext.Permits.Where(o => o.Nik == nik).OrderByDescending(o => o.Tanggal).FirstOrDefaultAsync();
                RequestApproval requestApproval = new RequestApproval();
                var simper = new Simper();
                if (permit != null)
                {
                    RequestApproval? reqApv = await _dbcontext.RequestApprovals.Where(o => o.ReqId == permit.ReqId && o.RequestStatus != "READY_TO_PRINT" && o.RequestStatus == "APPROVED")!.OrderByDescending(o => o.Id)!.FirstOrDefaultAsync()!;
                    requestApproval = reqApv!;
                    if (requestApproval != null)
                    {
                        permit.ApprovedById = requestApproval.ActionBy;
                        permit.ApprovedByName = requestApproval.ActionByName;
                        permit.ApprovedByTime = requestApproval.ActionTime;
                        qrCodeBack = $"{requestApproval.ActionBy}~{requestApproval.ActionTime}";
                        // result.Karyawan.QrCodeBack = EncryptionHelper.Encrypt(qrCodeBack, key, iv);
                        result.Karyawan.QrCodeBack = qrCodeBack;
                    }
                    simper = await _dbcontext.Simpers.Where(o => o.PermitId == permit.Id).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
                }

                return Ok(new
                {
                    Status = StatusCodes.Status200OK,
                    Message = "Success",
                    Data = new
                    {
                        Karyawan = result,
                        EmployeeCard = result2,
                        Permit = permit,
                        Approval = requestApproval ?? null,
                        Simper = simper,
                        //SignCode = EncryptionHelper.Decrypt(code, key, iv),
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message, Data = "" });
            }
        }

        [Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> Gets([FromQuery] PagingData pagingData)
        {
            var response = new ResponsePaging<List<EmployeeDto>>();
            int totalData = 0;
            try
            {
                // nik, nama, perusahaan, deparment, posisi, tgl_aktif, tgl_non_aktif
                var queryWithJoin = await (from p in _oneDbContext.Personals
                                           join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                           join m in _oneDbContext.MPerusahaans on e.IdMPerusahaan equals m.IdMPerusahaan
                                           join c in _oneDbContext.Perusahaans on m.IdPerusahaan equals c.IdPerusahaan
                                           from d in _oneDbContext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                           from pos in _oneDbContext.Positions.Where(a => a.IdPosisi == e.IdPosisi).DefaultIfEmpty() // LEFT JOIN
                                           from ena in _oneDbContext.EmployeeNonActives.Where(a => a.IdKary == e.IdKary).DefaultIfEmpty() // LEFT JOIN
                                           where d.IdPerusahaan == c.IdPerusahaan
                                           && pos.IdPerusahaan == c.IdPerusahaan
                                           && m.IdMPerusahaan == e.IdMPerusahaan
                                           && c.IdPerusahaan == pagingData.CompanyId
                                           select new EmployeeDto
                                           {
                                               Id = e.IdKary,
                                               PersonalId = p.IdPersonal,
                                               EmployeeId = e.NoNik,
                                               FullName = p.NamaLengkap,
                                               AliasName = p.NamaAlias,
                                               FatherName = p.NamaAyah,
                                               MotherName = p.NamaIbu,
                                               CompanyId = e.IdMPerusahaan,
                                               CompanyName = c.NamaPerusahaan,
                                               DepartmentId = e.IdDepart,
                                               DepartmentName = d.NamaDepartemen,
                                               PositionId = e.IdPosisi,
                                               PositionName = pos.NamaPosisi,
                                               ActiveDate = e.TglAktif,
                                               NonActiveDate = ena.TglNonaktif,
                                               NonActiveDescription = ena.KetNonaktif,
                                           }).ToListAsync();

                queryWithJoin = queryWithJoin.Where(o => o.DepartmentName == pagingData.Department).ToList();
                /*var queryWithJoin = await (from p in _oneDbContext.Personals
                                           join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                           join r in _oneDbContext.Religions on p.IdAgama equals r.IdAgama
                                           //join d in _oneDbContext.Departments on e.IdDepart equals d.Id
                                           //join l in _oneDbContext.Levels on e.IdLevel equals l.IdLevel
                                           //join pos in _oneDbContext.Positions on e.IdPosisi equals pos.IdPosisi
                                           join poh in _oneDbContext.POHs on e.IdPoh equals poh.IdPoh
                                           //join edu in _oneDbContext.Educations on p.IdPendidikan equals edu.IdPendidikan
                                           join m in _oneDbContext.MaritalStatuses on p.IdStatNikah equals m.IdStatusNikah
                                           join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                           //join a in _oneDbContext.Addresses on p.IdPersonal equals a.IdPersonal
                                           from d in _oneDbContext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                           from lvl in _oneDbContext.Levels.Where(a => a.IdLevel == e.IdLevel).DefaultIfEmpty() // LEFT JOIN
                                           from pos in _oneDbContext.Positions.Where(a => a.IdPosisi == e.IdPosisi).DefaultIfEmpty() // LEFT JOIN
                                           from edu in _oneDbContext.Educations.Where(a => a.IdPendidikan == p.IdPendidikan).DefaultIfEmpty() // LEFT JOIN
                                           from a in _oneDbContext.Addresses.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                           from ena in _oneDbContext.EmployeeNonActives.Where(a => a.IdKary == e.IdKary).DefaultIfEmpty() // LEFT JOIN
                                           from ec in _oneDbContext.EmergencyCalls.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                           where d.IdPerusahaan == e.IdMPerusahaan
                                           && lvl.IdPerusahaan == e.IdMPerusahaan
                                           && pos.IdPerusahaan == e.IdMPerusahaan
                                           && c.IdPerusahaan == e.IdMPerusahaan
                                           && a.Provinsi != "0"
                                           select new EmployeeDto
                                           {
                                               Id = e.IdKary,
                                               PersonalId = p.IdPersonal,
                                               EmployeeId = e.NoNik,
                                               FullName = p.NamaLengkap,
                                               AliasName = p.NamaAlias,
                                               ReligionId = p.IdAgama,
                                               ReligionName = r.NamaAgama,
                                               BirthDate = p.TglLahir,
                                               BirthPlace = p.TmpLahir,
                                               Gender = p.Jk,
                                               MaritalStatusId = p.IdStatNikah,
                                               MaritalStatusName = m.NamaStatusNikah,
                                               KTP = p.NoKtp,
                                               AddressName = a.Alamat,
                                               ProvinceId = a.Provinsi,
                                               Phone1 = p.Hp1,
                                               Phone2 = p.Hp2,
                                               EmergencyPhone = ec.HpEc,
                                               EmergencyPhoneName = ec.NamaEc,
                                               PrivateEmail = p.EmailPribadi,
                                               OfficeEmail = e.EmailKantor,
                                               EducationId = p.IdPendidikan,
                                               EducationLevel = edu.NamaPendidikan,
                                               SchoolName = p.NamaSekolah,
                                               Faculty = p.Fakultas,
                                               Major = p.Jurusan,
                                               Citizenship = p.WargaNegara,
                                               FatherName = p.NamaAyah,
                                               MotherName = p.NamaIbu,
                                               CompanyId = e.IdMPerusahaan,
                                               CompanyName = c.NamaPerusahaan,
                                               DepartmentId = e.IdDepart,
                                               DepartmentName = d.NamaDepartemen,
                                               LevelId = e.IdLevel,
                                               LevelName = lvl.NamaLevel,
                                               PositionId = e.IdPosisi,
                                               PositionName = pos.NamaPosisi,
                                               DoH = e.Doh,
                                               PoHId = e.IdPoh,
                                               PoHName = poh.NamaPoh,
                                               ActiveDate = e.TglAktif,
                                               NonActiveDate = ena.TglNonaktif,
                                               NonActiveDescription = ena.KetNonaktif,
                                           }).ToListAsync();*/

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    queryWithJoin = queryWithJoin.Where(x =>
                        x.EmployeeId!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.FullName!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.CompanyName!.ToLower().Contains(pagingData.Search.ToLower()) ||
                        x.DepartmentName!.ToLower().Contains(pagingData.Search.ToLower())).ToList();
                }

                totalData = queryWithJoin.Count();

                var pagedResult = queryWithJoin.OrderByDescending(o => o.Id)
                    .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                    .Take(pagingData.PageSize)
                    .ToList();

                response = new ResponsePaging<List<EmployeeDto>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalData,
                    RecordsFiltered = totalData,
                    Data = pagedResult,
                    IsError = false,
                };

                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<EmployeeDto>>
                {
                    Draw = pagingData.Draw,
                    Message = ex.Message,
                    IsError = true,
                };

                return BadRequest(response);
            }
        }

        /*[Authorize]
        [HttpGet("gets/page")]
        public async Task<ActionResult<IEnumerable<Karyawan>>> Gets([FromQuery] PagingData pagingData)
        {
            List<Karyawan> karyawan = new List<Karyawan>();
            var response = new ResponsePaging<List<Karyawan>>();
            try
            {
                if (pagingData.PageSize <= 0 || pagingData.PageSize <= 0)
                {
                    return BadRequest("Page number and page size must be greater than 0.");
                }

                var totalKaryawan = 0;

                if (!string.IsNullOrEmpty(pagingData.Search))
                {
                    totalKaryawan = await _oneDbContext.Karyawans
                        .Where(c => c.NoNik.Contains(pagingData.Search) 
                        || c.NamaLengkap.ToLower().Contains(pagingData.Search.ToLower()) 
                        || c.NamaPerusahaan.ToLower().Contains(pagingData.Search.ToLower())
                        || c.Depart.ToLower().Contains(pagingData.Search.ToLower())
                        || c.Posisi.ToLower().Contains(pagingData.Search.ToLower()))
                        .CountAsync();
                    karyawan = await _oneDbContext.Karyawans.Where(c => c.NoNik.Contains(pagingData.Search) 
                        || c.NamaLengkap.ToLower().Contains(pagingData.Search.ToLower()) 
                        || c.NamaPerusahaan.ToLower().Contains(pagingData.Search.ToLower())
                        || c.Depart.ToLower().Contains(pagingData.Search.ToLower())
                        || c.Posisi.ToLower().Contains(pagingData.Search.ToLower()))
                        .OrderByDescending(c => c.TglAktif)
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }
                else
                {
                    totalKaryawan = await _oneDbContext.Karyawans.CountAsync();
                    karyawan = await _oneDbContext.Karyawans
                        .OrderByDescending(c => c.TglAktif)
                        .Skip((pagingData.PageNumber - 1) * pagingData.PageSize)
                        .Take(pagingData.PageSize)
                        .ToListAsync();
                }


                response = new ResponsePaging<List<Karyawan>>
                {
                    Draw = pagingData.Draw,
                    RecordsTotal = totalKaryawan,
                    RecordsFiltered = totalKaryawan,
                    Data = karyawan,
                    IsError = false,
                };
            }
            catch (Exception ex)
            {
                response = new ResponsePaging<List<Karyawan>>
                {
                    Draw = pagingData.Draw,
                    Message = ex.Message,
                    IsError = true,
                };
            }

            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = response });
        }*/

        [Authorize]
        [HttpGet("get/qr/{id}")]
        public async Task<IActionResult> GetQR(string id)
        {
            try
            {
                /*var result = await (from k in _hanomanDbContext.Karyawans
                                    join p in _hanomanDbContext.Perusahaans on k.NamaPerusahaan equals p.NamaPerusahaan
                                    where k.NoNik == id
                                    select new
                                    {
                                        p.IdPerusahaan,
                                        k.TglLahir,
                                        k.Doh,
                                        k.NamaLengkap
                                    }).FirstOrDefaultAsync();*/
                var result = await (from p in _oneDbContext.Personals
                                    join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                    join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                    where e.NoNik == id
                                    select new
                                    {
                                        c.IdPerusahaan,
                                        p.TglLahir,
                                        e.Doh,
                                        p.NamaLengkap
                                    }
                                    ).FirstOrDefaultAsync();

                if (result == null)
                    return NotFound();

                var qrCodeFront = string.Concat(
                    result.IdPerusahaan,
                    result.TglLahir?.ToString("yyyyMMdd"),
                    result.Doh?.ToString("ddMMyyyy"),
                    result.NamaLengkap?.Substring(0, 3)
                );

                return Ok(new { QrCodeFront = qrCodeFront });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> Get(string id)
        {
            //var result = await _hanomanDbContext.Karyawans.FindAsync(id);
            /*var result = await (from p in _oneDbContext.Personals
                                       join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                       join r in _oneDbContext.Religions on p.IdAgama equals r.IdAgama
                                       //join d in _oneDbContext.Departments on e.IdDepart equals d.Id
                                       //join l in _oneDbContext.Levels on e.IdLevel equals l.IdLevel
                                       //join pos in _oneDbContext.Positions on e.IdPosisi equals pos.IdPosisi
                                       join poh in _oneDbContext.POHs on e.IdPoh equals poh.IdPoh
                                       //join edu in _oneDbContext.Educations on p.IdPendidikan equals edu.IdPendidikan
                                       join m in _oneDbContext.MaritalStatuses on p.IdStatNikah equals m.IdStatusNikah
                                       join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                       //join a in _oneDbContext.Addresses on p.IdPersonal equals a.IdPersonal
                                       from d in _oneDbContext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                       from lvl in _oneDbContext.Levels.Where(a => a.IdLevel == e.IdLevel).DefaultIfEmpty() // LEFT JOIN
                                       from pos in _oneDbContext.Positions.Where(a => a.IdPosisi == e.IdPosisi).DefaultIfEmpty() // LEFT JOIN
                                       from edu in _oneDbContext.Educations.Where(a => a.IdPendidikan == p.IdPendidikan).DefaultIfEmpty() // LEFT JOIN
                                       from a in _oneDbContext.Addresses.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                       from ena in _oneDbContext.EmployeeNonActives.Where(a => a.IdKary == e.IdKary).DefaultIfEmpty() // LEFT JOIN
                                       from ec in _oneDbContext.EmergencyCalls.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                       where d.IdPerusahaan == e.IdMPerusahaan
                                       && lvl.IdPerusahaan == e.IdMPerusahaan
                                       && pos.IdPerusahaan == e.IdMPerusahaan
                                       && c.IdPerusahaan == e.IdMPerusahaan
                                       && a.Provinsi != "0"
                                       && e.NoNik == id
                                       select new EmployeeDto
                                       {
                                           Id = e.IdKary,
                                           PersonalId = p.IdPersonal,
                                           EmployeeId = e.NoNik,
                                           FullName = p.NamaLengkap,
                                           AliasName = p.NamaAlias,
                                           ReligionId = p.IdAgama,
                                           ReligionName = r.NamaAgama,
                                           BirthDate = p.TglLahir,
                                           BirthPlace = p.TmpLahir,
                                           Gender = p.Jk,
                                           MaritalStatusId = p.IdStatNikah,
                                           MaritalStatusName = m.NamaStatusNikah,
                                           KTP = p.NoKtp,
                                           AddressName = a.Alamat,
                                           ProvinceId = a.Provinsi,
                                           Phone1 = p.Hp1,
                                           Phone2 = p.Hp2,
                                           EmergencyPhone = ec.HpEc,
                                           EmergencyPhoneName = ec.NamaEc,
                                           PrivateEmail = p.EmailPribadi,
                                           OfficeEmail = e.EmailKantor,
                                           EducationId = p.IdPendidikan,
                                           EducationLevel = edu.NamaPendidikan,
                                           SchoolName = p.NamaSekolah,
                                           Faculty = p.Fakultas,
                                           Major = p.Jurusan,
                                           Citizenship = p.WargaNegara,
                                           FatherName = p.NamaAyah,
                                           MotherName = p.NamaIbu,
                                           CompanyId = e.IdMPerusahaan,
                                           CompanyName = c.NamaPerusahaan,
                                           DepartmentId = e.IdDepart,
                                           DepartmentName = d.NamaDepartemen,
                                           LevelId = e.IdLevel,
                                           LevelName = lvl.NamaLevel,
                                           PositionId = e.IdPosisi,
                                           PositionName = pos.NamaPosisi,
                                           DoH = e.Doh,
                                           PoHId = e.IdPoh,
                                           PoHName = poh.NamaPoh,
                                           ActiveDate = e.TglAktif,
                                           NonActiveDate = ena.TglNonaktif,
                                           NonActiveDescription = ena.KetNonaktif,
                                       }).FirstOrDefaultAsync();*/
            var result = await (from p in _oneDbContext.Personals
                                join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                join r in _oneDbContext.Religions on p.IdAgama equals r.IdAgama
                                join m in _oneDbContext.MaritalStatuses on p.IdStatNikah equals m.IdStatusNikah
                                join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                from a in _oneDbContext.Addresses.Where(a => a.IdPersonal == p.IdPersonal).DefaultIfEmpty() // LEFT JOIN
                                from d in _oneDbContext.Departments.Where(a => a.Id == e.IdDepart).DefaultIfEmpty() // LEFT JOIN
                                from ena in _oneDbContext.EmployeeNonActives.Where(a => a.IdKary == e.IdKary).DefaultIfEmpty() // LEFT JOIN
                                where d.IdPerusahaan == e.IdMPerusahaan
                                && c.IdPerusahaan == e.IdMPerusahaan
                                && a.Provinsi != "0"
                                && e.NoNik == id                                
                                select new EmployeeDto
                                {
                                    Id = e.IdKary,
                                    PersonalId = p.IdPersonal,
                                    EmployeeId = e.NoNik,
                                    FullName = p.NamaLengkap,
                                    AliasName = p.NamaAlias,
                                    ReligionId = p.IdAgama,
                                    ReligionName = r.NamaAgama,
                                    BirthDate = p.TglLahir,
                                    BirthPlace = p.TmpLahir,
                                    Gender = p.Jk,
                                    MaritalStatusId = p.IdStatNikah,
                                    MaritalStatusName = m.NamaStatusNikah,
                                    KTP = p.NoKtp,
                                    AddressName = a.Alamat,
                                    ProvinceId = a.Provinsi,
                                    Phone1 = p.Hp1,
                                    Phone2 = p.Hp2,
                                    PrivateEmail = p.EmailPribadi,
                                    OfficeEmail = e.EmailKantor,
                                    EducationId = p.IdPendidikan,
                                    SchoolName = p.NamaSekolah,
                                    Faculty = p.Fakultas,
                                    Major = p.Jurusan,
                                    Citizenship = p.WargaNegara,
                                    FatherName = p.NamaAyah,
                                    MotherName = p.NamaIbu,
                                    CompanyId = e.IdMPerusahaan,
                                    CompanyName = c.NamaPerusahaan,
                                    DepartmentId = e.IdDepart,
                                    DepartmentName = d.NamaDepartemen,
                                    LevelId = e.IdLevel,
                                    PositionId = e.IdPosisi,
                                    DoH = e.Doh,
                                    PoHId = e.IdPoh,
                                    ActiveDate = e.TglAktif,
                                    NonActiveDate = ena.TglNonaktif,
                                    NonActiveDescription = ena.KetNonaktif,
                                }).FirstOrDefaultAsync();

            if (result == null)
            {
                return NotFound();
            }

            // return Ok(result);
            return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
        }

        [Authorize]
        [HttpGet("level/bycompany/{id}")]
        public async Task<IActionResult> GetLevelByCompany(int id)
        {
            try
            {
                var result = await _oneDbContext.Levels.Where(o => o.IdPerusahaan == id).ToListAsync();
                return Ok(new { Status = StatusCodes.Status200OK, Message = "Success", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("mcu/save")]
        public async Task<IActionResult> SaveMcu([FromBody] EmployeeMcuDto employeeMcuDto)
        {
            try
            {
                var data = new EmployeeMcu
                {
                    PermitId = employeeMcuDto.PermitId,
                    EmployeeId = employeeMcuDto.EmployeeId,
                    McuDate = employeeMcuDto.McuDate,
                    McuResult = employeeMcuDto.McuResult,
                    McuDescription = employeeMcuDto.McuDescription,
                    McuFile = employeeMcuDto.McuFile,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _dbcontext.EmployeeMcus.Add(data);
                await _dbcontext.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = data.Id }, data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = StatusCodes.Status400BadRequest, Message = ex.Message });
                throw;
            }
        }

        [HttpGet("history/ktp/{ktp}")]
        public async Task<IActionResult> GetHistoryAll(string ktp)
        {
            /*var historyWork = await (from p in _oneDbContext.Personals.Where(o => o.NoKtp == ktp)
                                 join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                 join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan into zz
                                 from c in zz.DefaultIfEmpty()
                                 join v in _oneDbContext.Violations on e.IdKary equals v.IdKary into xx
                                 from v in xx.DefaultIfEmpty()
                                 join m in _oneDbContext.ViolationMasters on v.IdLanggarJenis equals m.IdLanggarJenis into yy
                                 from m in yy.DefaultIfEmpty()
                                 select new
                                 {
                                     EmployeeId = e.NoNik,
                                     EmployeeName = p.NamaLengkap,
                                     CompanyName = c.NamaPerusahaan,
                                     DOH = e.Doh,
                                     ActiveDate = e.TglAktif,
                                     NonActivDate = e.TglNonaktif,
                                     NonActiveReason = e.AlasanNonaktif,
                                     ViolationCode = m.KodeLanggarJenis,
                                     ViolationType = m.LanggarJenis,
                                     PunishmentDate = v.TglPunishment,
                                     EndPunishment = v.TglAkhirLanggar,
                                     Url = v.UrlLanggar,
                                 }).ToListAsync();*/
            var historyWork = await (from p in _oneDbContext.Personals.Where(o => o.NoKtp == ktp)
                                     join e in _oneDbContext.Employees on p.IdPersonal equals e.IdPersonal
                                     join c in _oneDbContext.Perusahaans on e.IdMPerusahaan equals c.IdPerusahaan
                                     select new
                                     {
                                         IdKary = e.IdKary,
                                         EmployeeId = e.NoNik,
                                         EmployeeName = p.NamaLengkap,
                                         CompanyName = c.NamaPerusahaan,
                                         DOH = e.Doh,
                                         ActiveDate = e.TglAktif,
                                         NonActivDate = e.TglNonaktif,
                                         NonActiveReason = e.AlasanNonaktif,
                                     }).ToListAsync();
            if (historyWork == null)
            {
                return NotFound("History not found");
            }
            List<int?> idKary = historyWork.Select(item => (int?)item.IdKary).ToList();

            var historyViolation = await (from v in _oneDbContext.Violations
                                          join m in _oneDbContext.ViolationMasters
                                          on v.IdLanggarJenis equals m.IdLanggarJenis
                                          where idKary.Contains(v.IdKary)
                                          select new
                                          {
                                              IdKary = v.IdKary,
                                              PunishmentDate = v.TglPunishment,
                                              PunishmentEnd = v.TglAkhirLanggar,
                                              Description = v.KetLanggar,
                                              ViolationCode = m.KodeLanggarJenis,
                                              ViolationType = m.LanggarJenis
                                          }).ToListAsync();

            return Ok(new
            {
                HistoryWork = historyWork,
                HistoryViolation = historyViolation,
            });
        }
    }
}
