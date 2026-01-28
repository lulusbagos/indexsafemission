using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("vw_r_simper_approval_flow", Schema = "public")]
    public class VwRSimperApprovalFlow
    {
        [Key]
        [Column("req_id")]
        public string ReqId { get; set; }

        [Column("module")]
        public string? Module { get; set; }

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

        [Column("step_name")]
        public string? StepName { get; set; }

        [Column("workflow_level")]
        public int? WorkflowLevel { get; set; }

        [Column("approver_role_id")]
        public int? ApproverRoleId { get; set; }

        [Column("workflow_name")]
        public string? WorkflowName { get; set; }
    }
}
