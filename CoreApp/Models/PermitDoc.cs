using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_permit_doc", Schema = "public")]
    public class PermitDoc
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("permit_id")]
        public int? PermitId { get; set; }

        [StringLength(255)]
        [Column("document_name")]
        public string? DocumentName { get; set; }

        [StringLength(60)]
        [Column("file_name")]
        public string? Filename { get; set; }

        [StringLength(20)]
        [Column("file_type")]
        public string? FileType { get; set; }

        [StringLength(255)]
        [Column("file_path")]
        public string? FilePath { get; set; }

        [Column("is_clinic")]
        public bool? IsClinic { get; set; }

        [NotMapped]
        public IFormFile? File { get; set; }

        [NotMapped]
        public byte[]? FileData { get; set; }
        [NotMapped]
        public string? Nik { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("updated_by")]
        public string? UpdatedBy { get; set; }

        [Column("deleted_by")]
        public string? DeletedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }
}
