using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("vw_r_simper_doc", Schema = "public")]
    public class VwRSimperDoc
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("simper_id")]
        public string? SimperId { get; set; }

        [Column("document_name")]
        public string? DocumentName { get; set; }

        [Column("file_name")]
        public string? FileName { get; set; }

        [Column("file_path")]
        public string? FilePath { get; set; }

        [Column("file_type")]
        public string? FileType { get; set; }

        [Column("module")]
        public string? Module { get; set; }

        [Column("simper_status")]
        public string? SimperStatus { get; set; }

        [Column("permit_id")]
        public long? PermitId { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }
    }
}
