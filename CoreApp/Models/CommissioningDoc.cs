using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("commissioning_doc", Schema = "public")]
    public class CommissioningDoc
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("commissioning_id")]
        [StringLength(255)]
        public string? CommissioningId { get; set; }

        [Column("document_name")]
        [StringLength(255)]
        public string? DocumentName { get; set; }

        [Column("file_name")]
        [StringLength(255)]
        public string? Filename { get; set; }

        [Column("file_type")]
        [StringLength(50)] // Menyesuaikan tipe file (misalnya .pdf, .docx)
        public string? FileType { get; set; }

        [Column("file_path")]
        [StringLength(255)]
        public string? FilePath { get; set; }

        [Column("created_by")]
        [StringLength(255)]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [NotMapped]
        public string? EquipmentNo { get; set; }
    }
}
