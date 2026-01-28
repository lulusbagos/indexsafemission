using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("request_approval", Schema = "public")]
    public class RequestApproval
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nomor")]
        public string? Nomor { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("req_time")]
        public DateTime? ReqTime { get; set; }

        [Column("module")]
        public string? Module { get; set; }

        [Column("workflow_id")]
        public int? WorkflowId { get; set; }
        
        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("level_approval")]
        public int? LevelApproval { get; set; }

        [Column("req_status")]
        public string? RequestStatus { get; set; }

        [Column("status_approval")]
        public string? StatusApproval { get; set; }

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("signature_id")]
        public long? SignatureId { get; set; }

        [Column("is_current_document")]
        public bool? IsCurrentDocument { get; set; }

        [StringLength(255)]
        [Column("action_by")]
        public string? ActionBy { get; set; }

        [Column("action_by_name")]
        public string? ActionByName { get; set; }

        [Column("action_time")]
        public DateTime? ActionTime { get; set; }

        [Column("rejected_level")]
        public int? RejectedLevel { get; set; }

        [Column("rejected_by")]
        public string? RejectedBy { get; set; }

        [Column("rejected_role_id")]
        public int? RejectedRoleId { get; set; }

        [Column("revision_level")]
        public int? RevisionLevel { get; set; }

        [Column("revision_from")]
        public string? RevisionFrom { get; set; }

        [Column("revision_role_id")]
        public int? RevisionRoleId { get; set; }

        [Column("req_role_id")]
        public int? ReqRoleId { get; set; }

        [Column("created_company_id")]
        public int? CreatedCompanyId { get; set; }

        [Column("created_department_id")]
        public int? CreatedDepartmentId { get; set; }

        [NotMapped]
        public int? DocId { get; set; }
        [NotMapped]
        public string? DocIdString { get; set; }
        [NotMapped]
        public string? Department { get; set; }
    }
}
