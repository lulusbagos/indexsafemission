using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("vw_m_simper_workflow", Schema = "public")]
    public class VwMSimperWorkflow
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("module_id")]
        public string? ModuleId { get; set; }

        [Column("workflow_name")]
        public string? WorkflowName { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("level")]
        public int? Level { get; set; }

        [Column("step_name")]
        public string? StepName { get; set; }

        [Column("approver_role_id")]
        public int? ApproverRoleId { get; set; }
    }
}
