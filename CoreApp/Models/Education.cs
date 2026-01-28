using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_pendidikan")]
    public class Education
    {
        [Key]
        [Column("id_pendidikan")]
        public int IdPendidikan { get; set; }

        [Required]
        [Column("pendidikan", TypeName = "varchar(200)")]
        [StringLength(200)]
        public string? NamaPendidikan { get; set; }

        [Required]
        [Column("ket_pendidikan", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? KeteranganPendidikan { get; set; }

        [Required]
        [Column("stat_pendidikan", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatusPendidikan { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TanggalBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TanggalEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }
    }
}
