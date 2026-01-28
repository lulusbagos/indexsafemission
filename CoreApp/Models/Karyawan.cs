using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tbl_karyawan_one_db")]
    public class Karyawan
    {
        [Key]
        [Column("no_nik")]
        [StringLength(20)]
        public string? NoNik { get; set; }

        [Column("doh")]
        public DateTime? Doh { get; set; }

        [Column("tgl_aktif")]
        public DateTime? TglAktif { get; set; }

        [Column("klasifikasi")]
        [StringLength(50)]
        public string? Klasifikasi { get; set; }

        [Column("tgl_permanen")]
        public DateTime? TglPermanen { get; set; }

        [Column("tgl_nonaktif")]
        public DateTime? TglNonaktif { get; set; }

        [Column("nama_lengkap")]
        [StringLength(100)]
        public string? NamaLengkap { get; set; }

        [Column("nama_alias")]
        [StringLength(50)]
        public string? NamaAlias { get; set; }

        [Column("jk")]
        [StringLength(1)]
        public string? Jk { get; set; }

        [Column("tgl_lahir")]
        public DateTime? TglLahir { get; set; }

        [Column("stat_nikah")]
        [StringLength(20)]
        public string? StatNikah { get; set; }

        [Column("wn")]
        [StringLength(10)]
        public string? Wn { get; set; }

        [Column("email_pribadi")]
        [StringLength(100)]
        public string? EmailPribadi { get; set; }

        [Column("email_kantor")]
        [StringLength(100)]
        public string? EmailKantor { get; set; }

        [Column("hp_1")]
        [StringLength(20)]
        public string? Hp1 { get; set; }

        [Column("depart")]
        [StringLength(50)]
        public string? Depart { get; set; }

        [Column("section")]
        [StringLength(50)]
        public string? Section { get; set; }

        [Column("posisi")]
        [StringLength(100)]
        public string? Posisi { get; set; }

        [Column("level")]
        [StringLength(50)]
        public string? Level { get; set; }

        [Column("lokker")]
        [StringLength(50)]
        public string? Lokker { get; set; }

        [Column("roster")]
        [StringLength(50)]
        public string? Roster { get; set; }

        [Column("tipe")]
        [StringLength(20)]
        public string? Tipe { get; set; }

        [Column("nama_perusahaan")]
        [StringLength(100)]
        public string? NamaPerusahaan { get; set; }

        [Column("usia")]
        public int? Usia { get; set; }

        [Column("lama_bekerja")]
        public int? LamaBekerja { get; set; }

        [Column("stat_tinggal")]
        [StringLength(20)]
        public string? StatTinggal { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [NotMapped]
        public string IdPerusahaan { get; set; }

        [NotMapped]
        public string? QrCodeFront { get; set; }
        
        [NotMapped]
        public string? QrCodeBack { get; set; }
    }
}
