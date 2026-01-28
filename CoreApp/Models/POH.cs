using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_poh")]
    public class POH
    {
        [Key]
        [Column("id_poh")]
        public int IdPoh { get; set; }

        [Required]
        [Column("kd_poh", TypeName = "varchar(10)")]
        [StringLength(10)]
        public string? KodePoh { get; set; }

        [Required]
        [Column("poh", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? NamaPoh { get; set; }

        [Required]
        [Column("ket_poh", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? KeteranganPoh { get; set; }

        [Required]
        [Column("stat_poh", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatusPoh { get; set; }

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
