using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("vw_pengajuan_simper", Schema = "public")]
    public class VwPengajuanSimper
    {
        [Key]
        [Column("id")]
        public string Id { get; set; } = string.Empty;

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("permit_id")]
        public long? PermitId { get; set; }

        [Column("nomor")]
        public string? Nomor { get; set; }

        [Column("tanggal")]
        public DateTime? Tanggal { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("jenis_simper")]
        public string? JenisSimper { get; set; }

        [Column("company_id")]
        public int? CompanyId { get; set; }

        [Column("departemen")]
        public string? Departemen { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("employee_name")]
        public string? EmployeeName { get; set; }

        [Column("employee_department")]
        public string? EmployeeDepartment { get; set; }

        [Column("employee_role_id")]
        public int? EmployeeRoleId { get; set; }

        [Column("kendaraan")]
        public string? Kendaraan { get; set; }

        [Column("akses")]
        public string? Akses { get; set; }

        [Column("current_level")]
        public int? CurrentLevel { get; set; }

        [Column("current_status")]
        public string? CurrentStatus { get; set; }

        [Column("status_approval")]
        public string? StatusApproval { get; set; }

        [Column("is_rejected")]
        public bool? IsRejected { get; set; }

        [Column("last_action_by")]
        public string? LastActionBy { get; set; }

        [Column("last_action_by_name")]
        public string? LastActionByName { get; set; }

        [Column("last_action_time")]
        public DateTime? LastActionTime { get; set; }

        [Column("last_action_notes")]
        public string? LastActionNotes { get; set; }

        [Column("workflow_name")]
        public string? WorkflowName { get; set; }

        [Column("workflow_level")]
        public int? WorkflowLevel { get; set; }

        [Column("notification_id")]
        public int? NotificationId { get; set; }

        [Column("notification_title")]
        public string? NotificationTitle { get; set; }

        [Column("notification_description")]
        public string? NotificationDescription { get; set; }

        [Column("notification_time")]
        public DateTime? NotificationTime { get; set; }
    }
}
