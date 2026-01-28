using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("vw_permit_approval")] // mapping ke view
    public class VwReportApproval
    {
        [Key] // EF Core butuh key, meskipun view. Bisa gunakan "id" (dari tb_permit) atau gabungan
        [Column("id")]
        public int Id { get; set; }

        [Column("tanggal")]
        public DateTime? Tanggal { get; set; }

        [Column("nomor")]
        public string? Nomor { get; set; }

        [Column("pengajuan")]
        public string? Pengajuan { get; set; }

        [Column("nik")]
        public string? NIK { get; set; }

        [Column("nama")]
        public string? Nama { get; set; }

        [Column("perusahaan")]
        [StringLength(150)]
        public string? Perusahaan { get; set; }

        [Column("departemen")]
        public string? Departemen { get; set; }

        [Column("approval_id")]
        public int ApprovalId { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("level_approval")]
        public int? LevelApproval { get; set; }

        [Column("req_time")]
        public DateTime? ReqTime { get; set; }

        [Column("req_status")]
        [StringLength(20)]
        public string? ReqStatus { get; set; }

        [Column("notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Column("action_by")]
        [StringLength(50)]
        public string? ActionBy { get; set; }

        [Column("action_time")]
        public DateTime? ActionTime { get; set; }

        [Column("action_by_name")]
        [StringLength(150)]
        public string? ActionByName { get; set; }

        [Column("req_role_id")]
        public int? ReqRoleId { get; set; }

        [Column("created_company_id")]
        public int? CreatedCompanyId { get; set; }

        [Column("created_department_id")]
        public int? CreatedDepartmentId { get; set; }
    }
}
