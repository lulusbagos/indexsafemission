using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_karyawan")]
    public class Employee
    {
        [Key]
        [Column("id_kary")]
        public int IdKary { get; set; }

        [Required]
        [Column("id_personal")]
        public int IdPersonal { get; set; }

        [Required]
        [Column("id_perkerjaan")]
        public int IdPerkerjaan { get; set; }

        [Required]
        [Column("no_acr")]
        public long NoAcr { get; set; }

        [Required]
        [Column("no_nik")]
        [StringLength(50)]
        public string NoNik { get; set; }

        [Required]
        [Column("doh")]
        public DateTime? Doh { get; set; }

        [Required]
        [Column("tgl_aktif")]
        public DateTime? TglAktif { get; set; }

        [Required]
        [Column("id_depart")]
        public int IdDepart { get; set; }

        [Required]
        [Column("id_section")]
        public int IdSection { get; set; }

        [Required]
        [Column("id_posisi")]
        public int IdPosisi { get; set; }

        [Required]
        [Column("id_grade")]
        public int IdGrade { get; set; }

        [Required]
        [Column("id_level")]
        public int? IdLevel { get; set; }

        [Required]
        [Column("id_lokker")]
        public int? IdLokker { get; set; }

        [Required]
        [Column("id_lokterima")]
        public int? IdLokTerima { get; set; }

        [Required]
        [Column("id_poh")]
        public int? IdPoh { get; set; }

        [Required]
        [Column("id_roster")]
        public int? IdRoster { get; set; }

        [Required]
        [Column("id_klasifikasi")]
        public int? IdKlasifikasi { get; set; }

        [Required]
        [Column("paybase")]
        [StringLength(15)]
        public string? Paybase { get; set; }

        [Required]
        [Column("statpajak")]
        [StringLength(3)]
        public string? StatPajak { get; set; }

        [Required]
        [Column("id_tipe")]
        public int? IdTipe { get; set; }

        [Column("id_stat_tinggal")]
        public int? IdStatTinggal { get; set; }

        [Required]
        [Column("email_kantor")]
        [StringLength(200)]
        public string? EmailKantor { get; set; }

        [Required]
        [Column("tgl_permanen")]
        public DateTime? TglPermanen { get; set; }

        [Required]
        [Column("id_stat_perjanjian")]
        public int IdStatPerjanjian { get; set; }

        [Required]
        [Column("tgl_nonaktif")]
        public DateTime? TglNonaktif { get; set; }

        [Required]
        [Column("alasan_nonaktif")]
        [StringLength(2000)]
        public string? AlasanNonaktif { get; set; }

        [Column("url_foto")]
        [StringLength(2000)]
        public string? UrlFoto { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TglBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TglEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }

        [Required]
        [Column("id_m_perusahaan")]
        public int? IdMPerusahaan { get; set; }

        [NotMapped]
        public string? QrCodeFront {  get; set; }

        [NotMapped]
        public string? QrCodeBack { get; set; }
    }
}
