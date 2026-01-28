using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_level")]
    public class Levels
    {
        [Key]
        [Column("id_level")]
        public int IdLevel { get; set; }

        [Required]
        [Column("kd_level", TypeName = "varchar(10)")]
        [StringLength(10)]
        public string? KodeLevel { get; set; }

        [Required]
        [Column("level", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? NamaLevel { get; set; }

        [Required]
        [Column("ket_level", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? KeteranganLevel { get; set; }

        [Required]
        [Column("stat_level", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatusLevel { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TanggalBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TanggalEdit { get; set; }


        [Column("id_user")]
        public int? IdUser { get; set; }

        [Required]
        [Column("id_perusahaan")]
        public int? IdPerusahaan { get; set; }

        // Jika kamu memiliki entitas Perusahaan yang terkait:
        //[ForeignKey("IdPerusahaan")]
        //public virtual Perusahaan Perusahaan { get; set; }
    }
}
