using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_agama")]
    public class Religion
    {
        [Key]
        [Column("id_agama")]
        public int IdAgama { get; set; }

        [Required]
        [Column("agama")]
        [StringLength(50)]
        public string? NamaAgama { get; set; }

        [Required]
        [Column("ket_agama")]
        [StringLength(1000)]
        public string? KeteranganAgama { get; set; }

        [Required]
        [Column("stat_agama")]
        [StringLength(1)]
        public string? StatusAgama { get; set; } = "T";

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
