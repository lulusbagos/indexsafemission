using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_mcu")]
    public class Mcu
    {
        [Key]
        [Column("id_mcu")]
        public int IdMcu { get; set; }

        [Required]
        [Column("id_personal")]
        public int IdPersonal { get; set; }

        [Required]
        [Column("id_mcu_jenis")]
        public int IdMcuJenis { get; set; }

        [Required]
        [Column("tgl_mcu")]
        [DataType(DataType.Date)]
        public DateTime? TglMcu { get; set; }

        [Required]
        [Column("ket_mcu")]
        [MaxLength(2500)]
        public string? KetMcu { get; set; }

        [Required]
        [Column("hasil_follow_up")]
        [MaxLength(2500)]
        public string? HasilFollowUp { get; set; }

        [Required]
        [Column("tgl_follow_up")]
        [DataType(DataType.Date)]
        public DateTime? TglFollowUp { get; set; }

        [Required]
        [Column("tgl_akhir")]
        [DataType(DataType.Date)]
        public DateTime? TglAkhir { get; set; }

        [Required]
        [Column("url_file")]
        [MaxLength(500)]
        public string? UrlFile { get; set; }

        [Required]
        [Column("stat_mcu")]
        [MaxLength(1)]
        public string? StatMcu { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TglBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TglEdit { get; set; }

        [Required]
        [Column("id_perusahaan")]
        public int? IdPerusahaan { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }

        [NotMapped]
        public string? UrlFilePath { get; set; }

        [NotMapped]
        public string? HasilMcu { get; set; }
    }
}
