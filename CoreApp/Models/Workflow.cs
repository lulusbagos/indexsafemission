using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("workflow", Schema = "public")]
    public class Workflow
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [StringLength(255)]  // Menyesuaikan panjang string maksimal
        [Column("workflow_name")]
        public string? WorkflowName { get; set; }

        [Column("role_id")]
        public int? RoleId { get; set; }

        [NotMapped]
        public string? RoleName { get; set; }

        [Column("step_level")]
        public int? Level { get; set; }

        [Column("module_id")]
        public string? ModuleId { get; set; }
        [Column("module_name")]
        public string? ModuleName { get; set; }
        [Column("is_need_approval")]
        public bool? IsNeedApproval { get; set; }

        [Column("workflow_type")]
        public string? WorkflowType { get; set; }

        [Column("is_by_department")]
        public bool? IsByDepartment { get; set; }

        [Column("company_id")]
        public int? CompanyId { get; set; }

        [Column("company_name")]
        public string? CompanyName { get; set; }

        [Column("is_contractor")]
        public bool? IsContractor { get; set; }

        [Column("is_approve_ic")]
        public bool? IsApproveIc { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
