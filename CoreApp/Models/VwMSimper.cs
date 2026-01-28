using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("vw_m_simper", Schema = "public")]
    public class VwMSimper
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Column("permit_id")]
        public long? PermitId { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("tanggal")]
        public DateTime? Tanggal { get; set; }

        [Column("nomor")]
        public string? Nomor { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("company_id")]
        public int? CompanyId { get; set; }

        [Column("company_name")]
        public string? CompanyName { get; set; }

        [Column("departemen")]
        public string? Departemen { get; set; }

        [Column("jenis_simper")]
        public string? JenisSimper { get; set; }

        [Column("req_status")]
        public string? ReqStatus { get; set; }

        [Column("req_time")]
        public DateTime? ReqTime { get; set; }

        [Column("level_approval")]
        public int? LevelApproval { get; set; }

        [Column("req_role_id")]
        public int? ReqRoleId { get; set; }

        [Column("workflow_id")]
        public int? WorkflowId { get; set; }

        [Column("action_by")]
        public string? ActionBy { get; set; }

        [Column("action_time")]
        public DateTime? ActionTime { get; set; }

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("workflow_name")]
        public string? WorkflowName { get; set; }
    }
}
