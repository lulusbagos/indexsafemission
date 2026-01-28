using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_simper_doc", Schema = "public")]
    public class SimperDoc
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [Column("simper_id")]
        public long SimperId { get; set; }

        [StringLength(100)]
        [Column("file_type")]
        public string? FileType { get; set; }

        [StringLength(255)]
        [Column("document_name")]
        public string? DocumentName { get; set; }

        [StringLength(255)]
        [Column("file_name")]
        public string? Filename { get; set; }

        [StringLength(255)]
        [Column("file_path")]
        public string? FilePath { get; set; }

        [NotMapped]
        public string Module { get; set; } = "SIMPER";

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
