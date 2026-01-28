using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_langgar")]
    public class Violation
    {
        [Key]
        [Column("id_langgar")]
        public int IdLanggar { get; set; }

        [Required]
        [Column("id_kary")]
        public int? IdKary { get; set; }

        [Required]
        [Column("tgl_langgar", TypeName = "date")]
        public DateTime? TglLanggar { get; set; }

        [Required]
        [Column("tgl_punishment", TypeName = "date")]
        public DateTime? TglPunishment { get; set; }

        [Required]
        [Column("id_langgar_jenis")]
        public int? IdLanggarJenis { get; set; }

        [Required]
        [MaxLength(2500)]
        [Column("ket_langgar")]
        public string? KetLanggar { get; set; }

        [Required]
        [MaxLength(1000)]
        [Column("url_langgar")]
        public string? UrlLanggar { get; set; }

        [Required]
        [Column("tgl_akhir_langgar", TypeName = "date")]
        public DateTime? TglAkhirLanggar { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TglBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TglEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }
    }

    [Table("tb_langgar_jenis")]
    public class ViolationMaster
    {
        [Key]
        [Column("id_langgar_jenis")]
        public int IdLanggarJenis { get; set; }

        [Required]
        [Column("kode_langgar_jenis", TypeName = "char(8)")]
        [StringLength(8)]
        public string? KodeLanggarJenis { get; set; }

        [Required]
        [Column("langgar_jenis", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? LanggarJenis { get; set; }

        [Required]
        [Column("stat_langgar_jenis", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatLanggarJenis { get; set; } = "T";

        [Required]
        [Column("ket_langgar_jenis", TypeName = "varchar(2500)")]
        [StringLength(2500)]
        public string? KetLanggarJenis { get; set; }

        [Required]
        [Column("durasi_langgar_jenis")]
        public int? DurasiLanggarJenis { get; set; }

        [Required]
        [Column("jenis_durasi", TypeName = "varchar(20)")]
        [StringLength(20)]
        public string? JenisDurasi { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TglBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TglEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }
    }
}