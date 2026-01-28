using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("commissioning", Schema = "public")]
    public class Commissioning
    {
        [Key]
        [Column("id")]
        [StringLength(50)]  // Sesuaikan dengan tipe data di PostgreSQL (character varying)
        public string? Id { get; set; }

        [Column("submission_type")]
        [StringLength(255)]  // Sesuaikan panjang kolom dengan tipe data yang relevan
        public string? SubmissionType { get; set; }

        [Column("submition_date")]
        public DateTime? SubmitionDate { get; set; }

        [Column("status")]
        [StringLength(50)]
        public string? Status { get; set; }

        [Column("req_id")]
        [StringLength(50)]
        public string? ReqId { get; set; }

        [Column("submition_no")]
        [StringLength(50)]
        public string? SubmitionNo { get; set; }

        [Column("commissioning_access")]
        [StringLength(50)]
        public string? CommissioningAccess { get; set; }

        [Column("is_heavy_equipment")]
        [StringLength(50)]
        public string? IsHeavyEquipment { get; set; }

        [Column("equipment_no")]
        [StringLength(50)]
        public string? EquipmentNo { get; set; }

        [Column("equipment_type")]
        [StringLength(100)]
        public string? EquipmentType { get; set; }

        [Column("equipment_category")]
        [StringLength(100)]
        public string? EquipmentCategory { get; set; }

        [Column("equipment_merk")]
        [StringLength(100)]
        public string? EquipmentMerk { get; set; }

        [Column("equipment_model")]
        [StringLength(100)]
        public string? EquipmentModel { get; set; }

        [Column("equipment_chassis")]
        [StringLength(100)]
        public string? EquipmentChassis { get; set; }

        [Column("equipment_plate_no")]
        [StringLength(50)]
        public string? EquipmentPlateNo { get; set; }

        [Column("equipment_company_name")]
        [StringLength(255)]
        public string? EquipmentCompanyName { get; set; }

        [Column("equipment_product_year")]
        [StringLength(50)]
        public string? EquipmentProductYear { get; set; }

        [Column("equipment_age")]
        [StringLength(50)]
        public string? EquipmentAge { get; set; }

        [Column("equipment_department")]
        public string? EquipmentDepartment { get; set; }

        [Column("inspection_date")]
        public DateTime? InspectionDate { get; set; }

        [Column("graduation_date")]
        public DateTime? GraduationDate { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_name")]
        public string? CreatedName { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_by")]
        [StringLength(50)]
        public string? UpdatedBy { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_by")]
        [StringLength(50)]
        public string? DeletedBy { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [Column("reg_no")]
        public string? RegNo { get; set; }

        [NotMapped]
        public int? RoleId { get; set; }
        
        [NotMapped]
        public string? RoleName { get; set; }

        [NotMapped]
        public int? WorkflowId { get; set; }

        [NotMapped]
        public string? WorkflowName { get; set; }

        [NotMapped]
        public int? LevelApproval { get; set; }
        
        [NotMapped]
        public string? EquipmentPhotoBase64 { get; set; }
    }
}
