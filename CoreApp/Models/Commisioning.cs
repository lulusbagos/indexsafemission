using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("commisioning", Schema = "public")]
    public class Commisioning
    {
        [Key]
        [Column("id")]
        [StringLength(255)]  // Sesuai dengan karakter varying pada SQL
        public string Id { get; set; }

        [Column("submission_type")]
        [StringLength(255)]
        public string SubmissionType { get; set; }

        [Column("status")]
        [StringLength(255)]
        public string Status { get; set; }

        [Column("req_id")]
        [StringLength(255)]
        public string ReqId { get; set; }

        [Column("submition_no")]
        [StringLength(255)]
        public string SubmitionNo { get; set; }

        [Column("akses")]
        [StringLength(255)]
        public string Akses { get; set; }

        [Column("equipment_no")]
        [StringLength(255)]
        public string EquipmentNo { get; set; }

        [Column("company_name")]
        [StringLength(255)]
        public string CompanyName { get; set; }

        [Column("commisioning_type")]
        [StringLength(255)]
        public string CommisioningType { get; set; }

        [Column("tool_category")]
        [StringLength(255)]
        public string ToolCategory { get; set; }

        [Column("tool_type")]
        [StringLength(255)]
        public string ToolType { get; set; }

        [Column("submition_date")]
        public DateTime? SubmitionDate { get; set; }

        [Column("inspection_date")]
        public DateTime? InspectionDate { get; set; }

        [Column("graduation_date")]
        public DateTime? GraduationDate { get; set; }

        [Column("created_by")]
        [StringLength(255)]
        public string CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_by")]
        [StringLength(255)]
        public string UpdatedBy { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_by")]
        [StringLength(255)]
        public string DeletedBy { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }
}
