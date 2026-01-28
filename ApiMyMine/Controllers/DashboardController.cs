using CoreApp.DBContext;
using CoreApp.DTO;
using CoreApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        private IConfiguration _config;

        public DashboardController(AppDbContext context, IConfiguration configuration)
        {
            _dbcontext = context;
            _config = configuration;
        }

        // GET: api/PermitReport?tahun=2025
        [HttpGet("Gets/PermitSummaryRequest")]
        public async Task<IActionResult> GetPermitSummaryRequest([FromQuery] int? year = null, int? roleId = null, int? deptId = null, int? companyId = null)
        {
            return await GetSummaryInternal(year, roleId, deptId, companyId);
        }

        // POST: api/PermitReport
        // Body: { "tahun": 2025 }
        [HttpPost]
        public async Task<IActionResult> PostPermitSummaryRequest([FromBody] ParameterSearch param)
        {
            return await GetSummaryInternal(param.Year, param.ReqRoleId, param.CreatedDepartmentId, param.CreatedCompanyId);
        }

        // Private reusable function
        private async Task<IActionResult> GetSummaryInternal(int? year, int? roleId, int? deptId = 0, int? companyId = 0)
        {
            try
            {

                var sql = $@"
                    WITH tahun AS (
                        SELECT DISTINCT EXTRACT(YEAR FROM tanggal)::int AS thn FROM tb_permit
                    ),
                    bulan AS (
                        SELECT generate_series(1, 12) AS bln
                    )
                    SELECT 
                        t.thn AS Tahun,
                        LPAD(b.bln::text, 2, '0') AS PeriodeBulan,
                        TO_CHAR(TO_DATE(b.bln::text, 'MM'), 'Mon') AS NamaBulan,
                        COALESCE(COUNT(p.id), 0) AS Jumlah
                    FROM tahun t
                    CROSS JOIN bulan b
                    LEFT JOIN tb_permit p 
                        ON EXTRACT(MONTH FROM p.tanggal) = b.bln
                        AND EXTRACT(YEAR FROM p.tanggal) = t.thn
                        AND p.created_company_id = {companyId}
                    WHERE t.thn = {year}
                    GROUP BY t.thn, b.bln
                    ORDER BY t.thn, b.bln;
                ";

                if (roleId != 2)
                {
                    var sql2 = $@"
                        WITH tahun AS (
                            SELECT DISTINCT EXTRACT(YEAR FROM tanggal)::int AS thn FROM tb_permit
                        ),
                        bulan AS (
                            SELECT generate_series(1, 12) AS bln
                        )
                        SELECT 
                            t.thn AS Tahun,
                            LPAD(b.bln::text, 2, '0') AS PeriodeBulan,
                            TO_CHAR(TO_DATE(b.bln::text, 'MM'), 'Mon') AS NamaBulan,
                            COALESCE(COUNT(p.id), 0) AS Jumlah
                        FROM tahun t
                        CROSS JOIN bulan b
                        LEFT JOIN tb_permit p 
                            ON EXTRACT(MONTH FROM p.tanggal) = b.bln
                            AND EXTRACT(YEAR FROM p.tanggal) = t.thn
                            AND p.status != 'DRAFT'
                            AND p.status != 'CLOSED'
                            AND p.created_department_id = {deptId}
                            AND p.created_company_id = {companyId}
                        WHERE t.thn = {year}
                        GROUP BY t.thn, b.bln
                        ORDER BY t.thn, b.bln;
                    ";

                    var result2 = await _dbcontext.Database
                        .SqlQueryRaw<PermitSummary>(sql2)
                        .ToListAsync();
                    return Ok(new
                    {
                        Status = 200,
                        Message = "Success",
                        Data = result2,
                    });
                }

                var result = await _dbcontext.Database
                    .SqlQueryRaw<PermitSummary>(sql)
                    .ToListAsync();

                return Ok(new
                {
                    Status = 200,
                    Message = "Success",
                    Data = result,
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = StatusCodes.Status400BadRequest,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("Gets/PermitSummaryPrinted")]
        public async Task<IActionResult> GetPermitSummaryPrinted([FromQuery] int? year = null, int? roleId = null, int? deptId = null, int? companyId = null)
        {
            return await GetSummaryPrinted(year, roleId, deptId, companyId);
        }

        private async Task<IActionResult> GetSummaryPrinted(int? year, int? roleId, int? deptId = 0, int? companyId = 0)
        {
            try
            {
                var sql = $@"
                    WITH tahun AS (
                        SELECT DISTINCT EXTRACT(YEAR FROM req_time)::int AS thn 
                        FROM request_approval
                    ),
                    bulan AS (
                        SELECT generate_series(1, 12) AS bln
                    )
                    SELECT 
                        t.thn AS Tahun,
                        LPAD(b.bln::text, 2, '0') AS PeriodeBulan,              -- 01, 02, 03, ...
                        TO_CHAR(TO_DATE(b.bln::text, 'MM'), 'Mon') AS NamaBulan, -- Jan, Feb, ...
                        COALESCE(COUNT(r.id), 0) AS Jumlah
                    FROM tahun t
                    CROSS JOIN bulan b
                    LEFT JOIN request_approval r 
                        ON EXTRACT(MONTH FROM r.req_time) = b.bln
                        AND EXTRACT(YEAR FROM r.req_time) = t.thn
                        AND r.is_current_document = true
                        AND r.req_status = 'PRINTED'
                        AND r.created_company_id = {companyId}
                        AND EXTRACT(YEAR FROM req_time) = {year}
                    GROUP BY t.thn, b.bln
                    ORDER BY t.thn, b.bln;
                ";

                if (roleId != 2)
                {
                    var sql2 = $@"
                        WITH tahun AS (
                            SELECT DISTINCT EXTRACT(YEAR FROM req_time)::int AS thn 
                            FROM request_approval
                        ),
                        bulan AS (
                            SELECT generate_series(1, 12) AS bln
                        )
                        SELECT 
                            t.thn AS Tahun,
                            LPAD(b.bln::text, 2, '0') AS PeriodeBulan,              -- 01, 02, 03, ...
                            TO_CHAR(TO_DATE(b.bln::text, 'MM'), 'Mon') AS NamaBulan, -- Jan, Feb, ...
                            COALESCE(COUNT(r.id), 0) AS Jumlah
                        FROM tahun t
                        CROSS JOIN bulan b
                        LEFT JOIN request_approval r 
                            ON EXTRACT(MONTH FROM r.req_time) = b.bln
                            AND EXTRACT(YEAR FROM r.req_time) = t.thn
                            AND r.is_current_document = true
                            AND r.req_status = 'PRINTED'
                            AND r.created_company_id = {companyId}
                            AND r.created_department_id = {deptId}
                            AND EXTRACT(YEAR FROM req_time) = {year}
                        GROUP BY t.thn, b.bln
                        ORDER BY t.thn, b.bln;
                    ";

                    var result2 = await _dbcontext.Database
                        .SqlQueryRaw<PermitSummary>(sql2)
                        .ToListAsync();

                    return Ok(new
                    {
                        Status = 200,
                        Message = "Success",
                        Data = result2
                    });
                }

                var result = await _dbcontext.Database
                .SqlQueryRaw<PermitSummary>(sql)
                .ToListAsync();

                return Ok(new
                {
                    Status = 200,
                    Message = "Success",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = StatusCodes.Status400BadRequest,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("Gets/PermitSummaryType")]
        public async Task<IActionResult> GetPermitSummaryType([FromQuery] int? year = null, int? roleId = null, int? deptId = null, int? companyId = null)
        {
            return await GetSummaryType(year, roleId, deptId, companyId);
        }

        private async Task<IActionResult> GetSummaryType(int? year, int? roleId, int? deptId = 0, int? companyId = 0)
        {
            try
            {
                var sql = $@"
                    WITH
                    tahun AS (
                        SELECT DISTINCT EXTRACT(YEAR FROM tanggal)::int AS thn
                        FROM tb_permit
                    ),
                    bulan AS (
                        SELECT generate_series(1, 12) AS bln
                    ),
                    pengajuan AS (
                        SELECT DISTINCT pengajuan FROM tb_permit
                    )
                    SELECT
                        p.pengajuan AS Pengajuan,
                        t.thn AS Tahun,
                        LPAD(b.bln::text, 2, '0') AS PeriodeBulan,               -- 01, 02, 03 ...
                        TO_CHAR(TO_DATE(b.bln::text, 'MM'), 'Mon') AS NamaBulan, -- Jan, Feb, Mar ...
                        COALESCE(COUNT(tp.id), 0) AS Jumlah
                    FROM pengajuan p
                    CROSS JOIN tahun t
                    CROSS JOIN bulan b
                    LEFT JOIN tb_permit tp
                        ON tp.pengajuan = p.pengajuan
                        AND EXTRACT(MONTH FROM tp.tanggal) = b.bln
                        AND EXTRACT(YEAR FROM tp.tanggal) = t.thn
                        AND tp.created_company_id = {companyId}
                    GROUP BY p.pengajuan, t.thn, b.bln
                    ORDER BY p.pengajuan, t.thn, b.bln;

                    ";

                if (roleId != 2)
                {
                    var sql2 = $@"
                        WITH
                        tahun AS (
                            SELECT DISTINCT EXTRACT(YEAR FROM tanggal)::int AS thn
                            FROM tb_permit
                        ),
                        bulan AS (
                            SELECT generate_series(1, 12) AS bln
                        ),
                        pengajuan AS (
                            SELECT DISTINCT pengajuan FROM tb_permit
                        )
                        SELECT
                            p.pengajuan AS Pengajuan,
                            t.thn AS Tahun,
                            LPAD(b.bln::text, 2, '0') AS PeriodeBulan,               -- 01, 02, 03 ...
                            TO_CHAR(TO_DATE(b.bln::text, 'MM'), 'Mon') AS NamaBulan, -- Jan, Feb, Mar ...
                            COALESCE(COUNT(tp.id), 0) AS Jumlah
                        FROM pengajuan p
                        CROSS JOIN tahun t
                        CROSS JOIN bulan b
                        LEFT JOIN tb_permit tp
                            ON tp.pengajuan = p.pengajuan
                            AND EXTRACT(MONTH FROM tp.tanggal) = b.bln
                            AND EXTRACT(YEAR FROM tp.tanggal) = t.thn
                            AND tp.status != 'DRAFT'
                            AND tp.status != 'CLOSED'
                            AND tp.created_department_id = {deptId}
                            AND tp.created_company_id = {companyId}
                        GROUP BY p.pengajuan, t.thn, b.bln
                        ORDER BY p.pengajuan, t.thn, b.bln;
                        ";

                    var result2 = await _dbcontext.Database
                        .SqlQueryRaw<PermitSummaryType>(sql2)
                        .ToListAsync();

                    return Ok(new
                    {
                        Status = 200,
                        Message = "Success",
                        Data = new
                        {
                            Permanent = result2.Where(o => o.Pengajuan == "MINE_PERMIT").ToList(),
                            Temporary = result2.Where(o => o.Pengajuan == "MINE_PERMIT_TEMPORARY").ToList(),
                            Visitor = result2.Where(o => o.Pengajuan == "MINE_PERMIT_VISITOR").ToList()
                        },
                    });
                }

                var result = await _dbcontext.Database
                    .SqlQueryRaw<PermitSummaryType>(sql)
                    .ToListAsync();

                return Ok(new
                {
                    Status = 200,
                    Message = "Success",
                    Data = new
                    {
                        Permanent = result.Where(o => o.Pengajuan == "MINE_PERMIT").ToList(),
                        Temporary = result.Where(o => o.Pengajuan == "MINE_PERMIT_TEMPORARY").ToList(),
                        Visitor = result.Where(o => o.Pengajuan == "MINE_PERMIT_VISITOR").ToList()
                    },
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = StatusCodes.Status400BadRequest,
                    Message = ex.Message
                });
            }
        }
    }
}
