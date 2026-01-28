using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_stat_nikah")]
    public class MaritalStatus
    {
        [Key]
        [Column("id_stat_nikah")]
        public int IdStatusNikah { get; set; }

        [Required]
        [Column("kode_stat_nikah", TypeName = "varchar(20)")]
        [StringLength(20)]
        public string? KodeStatusNikah { get; set; }

        [Required]
        [Column("stat_nikah", TypeName = "varchar(50)")]
        [StringLength(50)]
        public string? NamaStatusNikah { get; set; }

        [Required]
        [Column("ket_nikah", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? KeteranganNikah { get; set; }

        [Required]
        [Column("stat_aktif_nikah", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatusAktifNikah { get; set; }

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
