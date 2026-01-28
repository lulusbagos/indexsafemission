using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("employee_mcu", Schema = "public")]
    public class EmployeeMcu
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("permit_id")]
        [MaxLength(255)]
        public int? PermitId { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("mcu_date")]
        public DateTime? McuDate { get; set; }

        [Column("mcu_result")]
        [MaxLength(255)]
        public string? McuResult { get; set; }

        [Column("mcu_description")]
        [MaxLength(255)]
        public string? McuDescription { get; set; }

        [Column("follow_up_date")]
        [MaxLength(255)]
        public string? FollowUpDate { get; set; }

        [Column("follow_up_result")]
        [MaxLength(255)]
        public string? FollowUpResult { get; set; }

        [Column("follow_up_description")]
        [MaxLength(255)]
        public string? FollowUpDescription { get; set; }

        [Column("mcu_file")]
        [MaxLength(255)]
        public string? McuFile { get; set; }

        [Column("created_by")]
        [MaxLength(255)]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_by")]
        [MaxLength(255)]
        public string? UpdatedBy { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
