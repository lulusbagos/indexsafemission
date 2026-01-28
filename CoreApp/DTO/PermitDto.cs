using CoreApp.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CoreApp.DTO
{
    public class PermitDto
    {
        public int Id { get; set; }
        public DateTime? Tanggal { get; set; }

        public string? Nomor { get; set; }
        public string? ReqId { get; set; }
        public string? Status { get; set; }
        public string? Pengajuan { get; set; }
        public string? TipePengajuan { get; set; }
        public string? Perusahaan { get; set; }
        public string? Nik { get; set; }
        public string? Nama { get; set; }
        public string? Departemen { get; set; }
        public DateTime? MulaiKerja { get; set; }
        public int? WorkflowId { get; set; }
        public string? WorkflowName { get; set; }
        public int? LevelApproval { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public int? CompanyId { get; set; }
        public int? DepartmentId { get; set; }
        public int? CreatedCompanyId { get; set; }
        public int? CreatedDepartmentId { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedName { get; set;}
    }
}
