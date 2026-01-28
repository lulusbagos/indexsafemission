using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_alamat_ktp")]
    public class Address
    {
        [Key]
        [Column("id_alamat_ktp")]
        public int IdAlamatKtp { get; set; }

        [Required]
        [Column("id_personal")]
        public int? IdPersonal { get; set; }

        [Required]
        [Column("alamat_ktp", TypeName = "varchar(500)")]
        [StringLength(500)]
        public string? Alamat { get; set; }

        [Required]
        [Column("rt_ktp", TypeName = "char(5)")]
        [StringLength(5)]
        public string? Rt { get; set; }

        [Required]
        [Column("rw_ktp", TypeName = "char(5)")]
        [StringLength(5)]
        public string? Rw { get; set; }

        [Required]
        [Column("kel_ktp", TypeName = "varchar(12)")]
        [StringLength(12)]
        public string? Kelurahan { get; set; }

        [Required]
        [Column("kec_ktp", TypeName = "varchar(9)")]
        [StringLength(9)]
        public string? Kecamatan { get; set; }

        [Required]
        [Column("kab_ktp", TypeName = "varchar(6)")]
        [StringLength(6)]
        public string? Kabupaten { get; set; }

        [Required]
        [Column("prov_ktp", TypeName = "varchar(3)")]
        [StringLength(3)]
        public string? Provinsi { get; set; }

        [Required]
        [Column("kode_pos_ktp")]
        public int KodePos { get; set; }

        [Required]
        [Column("ket_alamat_ktp", TypeName = "varchar(50)")]
        [StringLength(50)]
        public string? KeteranganAlamat { get; set; }

        [Required]
        [Column("stat_alamat_ktp", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatusAlamat { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TanggalBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TanggalEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }

        // Jika id_personal berelasi ke entitas Personal:
        // [ForeignKey("IdPersonal")]
        // public virtual Personal Personal { get; set; }
    }
}
