using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_perusahaan")]
    public class Perusahaan
    {
        [Key]
        [Column("id_perusahaan")]
        public int IdPerusahaan { get; set; }

        [Required]
        [Column("id_parent")]
        public int IdParent { get; set; }

        [Required]
        [Column("kode_perusahaan", TypeName = "varchar(10)")]
        [StringLength(10)]
        public string? KodePerusahaan { get; set; }

        [Required]
        [Column("nama_perusahaan", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? NamaPerusahaan { get; set; }

        [Required]
        [Column("alamat_perusahaan", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? Alamat { get; set; }

        [Required]
        [Column("kel_perusahaan", TypeName = "varchar(12)")]
        [StringLength(12)]
        public string? Kelurahan { get; set; }

        [Required]
        [Column("kec_perusahaan", TypeName = "varchar(9)")]
        [StringLength(9)]
        public string? Kecamatan { get; set; }

        [Required]
        [Column("kab_perusahaan", TypeName = "varchar(6)")]
        [StringLength(6)]
        public string? Kabupaten { get; set; }

        [Required]
        [Column("prov_perusahaan", TypeName = "varchar(3)")]
        [StringLength(3)]
        public string? Provinsi { get; set; }

        [Required]
        [Column("kodepos_perusahaan")]
        public int? KodePos { get; set; }

        [Required]
        [Column("telp_perusahaan", TypeName = "varchar(10)")]
        [StringLength(10)]
        public string? Telepon { get; set; }

        [Required]
        [Column("email_perusahaan", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required]
        [Column("website_perusahaan", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? Website { get; set; }

        [Required]
        [Column("npwp_perusahaan", TypeName = "varchar(20)")]
        [StringLength(20)]
        public string? NPWP { get; set; }

        [Required]
        [Column("stat_perusahaan", TypeName = "char(1)")]
        [StringLength(1)]
        public string? Status { get; set; }

        [Required]
        [Column("ket_perusahaan", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? Keterangan { get; set; }

        [Required]
        [Column("kegiatan", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? Kegiatan { get; set; }

        [Required]
        [Column("url_rk3l", TypeName = "varchar(250)")]
        [StringLength(250)]
        public string? UrlRk3l { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TanggalDibuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TanggalEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }

        // Relasi ke Departemen (satu perusahaan bisa punya banyak departemen)
        public virtual ICollection<Department>? Departs { get; set; }
    }

    [Table("tb_m_perusahaan")]
    public class MPerusahaan
    {
        [Key]
        [Column("id_m_perusahaan")]
        public int IdMPerusahaan { get; set; }

        [Required]
        [Column("id_parent")]
        public int IdParent { get; set; } = 0;

        [Required]
        [Column("id_perusahaan")]
        public int IdPerusahaan { get; set; } = 0;

        [Required]
        [Column("nama_m_perusahaan")]
        [StringLength(200)]
        public string NamaMPerusahaan { get; set; } = string.Empty;

        [Required]
        [Column("id_jenis_perusahaan")]
        public int IdJenisPerusahaan { get; set; } = 0;

        [Required]
        [Column("stat_m_perusahaan")]
        [StringLength(1)]
        public string StatMPerusahaan { get; set; } = "T";

        [Required]
        [Column("url_rk3l")]
        [StringLength(500)]
        public string UrlRk3l { get; set; } = string.Empty;

        [Required]
        [Column("tgl_buat")]
        public DateTime TglBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime TglEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int IdUser { get; set; }
    }
}
