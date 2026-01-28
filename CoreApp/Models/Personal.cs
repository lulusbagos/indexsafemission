using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("tb_personal")]
    public class Personal
    {
        [Key]
        [Column("id_personal")]
        public int IdPersonal { get; set; }

        [Required]
        [Column("no_ktp")]
        [StringLength(50)]
        public string? NoKtp { get; set; }

        [Required]
        [Column("no_kk")]
        [StringLength(50)]
        public string? NoKk { get; set; }

        [Required]
        [Column("nama_lengkap")]
        [StringLength(200)]
        public string? NamaLengkap { get; set; }

        [Required]
        [Column("nama_alias")]
        [StringLength(200)]
        public string? NamaAlias { get; set; }

        [Required]
        [Column("jk")]
        [StringLength(15)]
        public string? Jk { get; set; }

        [Required]
        [Column("tmp_lahir")]
        [StringLength(100)]
        public string TmpLahir { get; set; }

        [Required]
        [Column("tgl_lahir")]
        public DateTime? TglLahir { get; set; }

        [Required]
        [Column("id_stat_nikah")]
        public int IdStatNikah { get; set; }

        [Required]
        [Column("id_agama")]
        public int IdAgama { get; set; }

        [Required]
        [Column("warga_negara")]
        [StringLength(5)]
        public string? WargaNegara { get; set; }

        [Required]
        [Column("email_pribadi")]
        [StringLength(100)]
        public string? EmailPribadi { get; set; }

        [Required]
        [Column("hp_1")]
        [StringLength(60)]
        public string? Hp1 { get; set; }

        [Required]
        [Column("hp_2")]
        [StringLength(60)]
        public string? Hp2 { get; set; }

        [Required]
        [Column("nama_ibu")]
        [StringLength(100)]
        public string? NamaIbu { get; set; }

        [Required]
        [Column("stat_ibu")]
        [StringLength(1)]
        public string? StatIbu { get; set; }

        [Required]
        [Column("nama_ayah")]
        [StringLength(100)]
        public string? NamaAyah { get; set; }

        [Required]
        [Column("stat_ayah")]
        [StringLength(1)]
        public string? StatAyah { get; set; }

        [Required]
        [Column("no_bpjstk")]
        [StringLength(25)]
        public string? NoBpjstk { get; set; }

        [Required]
        [Column("no_bpjskes")]
        [StringLength(25)]
        public string? NoBpjskes { get; set; }

        [Required]
        [Column("no_bpjspensiun")]
        [StringLength(25)]
        public string? NoBpjsPensiun { get; set; }

        [Required]
        [Column("no_equity")]
        [StringLength(25)]
        public string? NoEquity { get; set; }

        [Required]
        [Column("no_npwp")]
        [StringLength(25)]
        public string? NoNpwp { get; set; }

        [Required]
        [Column("id_pendidikan")]
        public int IdPendidikan { get; set; }

        [Required]
        [Column("nama_sekolah")]
        [StringLength(200)]
        public string? NamaSekolah { get; set; }

        [Required]
        [Column("fakultas")]
        [StringLength(200)]
        public string? Fakultas { get; set; }

        [Required]
        [Column("jurusan")]
        [StringLength(200)]
        public string? Jurusan { get; set; }

        [Required]
        [Column("url_pendukung")]
        [StringLength(200)]
        public string? UrlPendukung { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TglBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TglEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int IdUser { get; set; }
    }
}
