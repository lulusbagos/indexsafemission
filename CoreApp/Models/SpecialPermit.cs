using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("special_permit", Schema = "public")]
    public class SpecialPermit
    {
        [Key, Column("id")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? Id { get; set; }

        [Column("activity_type")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? ActivityType { get; set; }

        [Column("status")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? Status { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("issue_date")]
        public DateTime? IssueDate { get; set; }

        [Column("issue_time")]
        public TimeSpan? IssueTime { get; set; }

        [Column("pjo_nik")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? PjoNik { get; set; }

        [Column("pjo_name")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? PjoName { get; set; }

        [Column("inspector_nik")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? InspectorNik { get; set; }

        [Column("inspector_name")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? InspectorName { get; set; }

        [Column("department")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? Department { get; set; }

        [Column("implementing_contractor")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? ImplementingContractor { get; set; }

        [Column("applicant_nik")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? ApplicantNik { get; set; }

        [Column("applicant_name")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? ApplicantName { get; set; }

        [Column("work_location")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? WorkLocation { get; set; }

        [Column("phone")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? Phone { get; set; }

        [Column("responsible_person_nik")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? ResponsiblePersonNik { get; set; }

        [Column("responsible_person_name")]
        [StringLength(255)] // Sesuaikan panjangnya jika perlu
        public string? ResponsiblePersonName { get; set; }

        [Column("start_date")]
        public DateTime? StartDate { get; set; }

        [Column("end_date")]
        public DateTime? EndDate { get; set; }

        [Column("rigth_job_location")]
        public string? RightJobLocation { get; set; }

        [Column("job_description")]
        public string? JobDescription { get; set; }

        [Column("nik_who_allowed")]
        public string? NikWhoAllowed { get; set; }

        [Column("name_who_allowed")]
        public string? NameWhoAllowed { get; set; }

        [Column("special_equipment")]
        public string? SpecialEquipment { get; set; }

        [Column("work_related_hazard")]
        public string? WorkRelatedHazard { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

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
        public bool? IsNew { get; set; }
    }

    [Table("requirements_job_quetion")]
    public class RequirementsJobQuetion
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("activity_type")]
        [MaxLength(255)]
        public string? ActivityType { get; set; }

        [Column("nomor")]
        public long? Nomor { get; set; }

        [Column("item_checked")]
        [MaxLength(255)]
        public string? ItemChecked { get; set; }

        [Column("item_type")]
        public string? ItemType { get; set; }

        [Column("ref_id")]
        public long? RefId { get; set; }

        [NotMapped]
        public List<RequirementsJobQuetion?>? SubItemChecked { get; set; }
    }

    [Table("requirements_job_answer", Schema = "public")]
    public class RequirementsJobAnswer
    {
        [Key]
        [Column("id")]
        public long? Id { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("special_permit_id")]
        public string? SpecialPermitId { get; set; }

        [Column("question_id")]
        public long? QuestionId { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("multiple_choice")]
        public string? MultipleChoiceAnswer { get; set; }

        [Column("text_answer")]
        public string? TextAnswer { get; set; }

        [Column("value_subitem")]
        public string? ValueSubitem { get; set; }

        [Column("unit_subitem")]
        public string? UnitSubitem { get; set; }

        [Column("duration_subitem")]
        public string? DurationSubitem { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }

    [Table("special_permit_doc", Schema = "public")]
    public class SpecialPermitDoc
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("special_permit_id")]
        [StringLength(255)]
        public string? SpecialPermitId { get; set; }

        [Column("document_name")]
        [StringLength(255)]
        public string? DocumentName { get; set; }

        [Column("description")]
        [StringLength(255)]
        public string? Description { get; set; }

        [Column("file_name")]
        [StringLength(255)]
        public string? FileName { get; set; }

        [Column("file_type")]
        [StringLength(255)]
        public string? FileType { get; set; }

        [Column("file_path")]
        [StringLength(255)]
        public string? FilePath { get; set; }

        [Column("created_by")]
        [StringLength(255)]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
