using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_karyawan_nonaktif")]
    public class EmployeeNonActive
    {
        [Key]
        [Column("id_kary_nonaktif")]
        public int IdKaryNonaktif { get; set; }

        [Required]
        [Column("id_kary")]
        public int IdKary { get; set; }

        [Required]
        [Column("tgl_nonaktif", TypeName = "date")]
        public DateTime TglNonaktif { get; set; } = new DateTime(1970, 1, 1);

        [Required]
        [Column("id_alasan_nonaktif")]
        public int IdAlasanNonaktif { get; set; } = 0;

        [Required]
        [StringLength(2000)]
        [Column("ket_nonaktif")]
        public string KetNonaktif { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        [Column("url_berkas_nonaktif")]
        public string UrlBerkasNonaktif { get; set; } = string.Empty;

        [Required]
        [Column("tgl_buat")]
        public DateTime TglBuat { get; set; } = new DateTime(1970, 1, 1);

        [Required]
        [Column("tgl_edit")]
        public DateTime TglEdit { get; set; } = new DateTime(1970, 1, 1);

        [Required]
        [Column("id_user")]
        public int IdUser { get; set; } = 0;
    }
}
