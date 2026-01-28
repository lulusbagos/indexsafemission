using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_depart")]
    public class Department
    {
        [Key]
        [Column("id_depart")]
        public int Id { get; set; }

        [Required]
        [Column("kd_depart", TypeName = "char(8)")]
        [StringLength(8)]
        public string? KodeDepartemen { get; set; }

        [Column("depart", TypeName = "varchar(100)")]
        [StringLength(100)]
        public string? NamaDepartemen { get; set; }

        [Column("ket_depart", TypeName = "varchar(300)")]
        [StringLength(300)]
        public string? Keterangan { get; set; }

        [Column("stat_depart", TypeName = "char(1)")]
        [StringLength(1)]
        public string? Status { get; set; }

        [Column("tgl_buat")]
        public DateTime? TanggalDibuat { get; set; }

        [Column("tgl_edit")]
        public DateTime? TanggalEdit { get; set; }

        [Column("id_user")]
        public int? IdUser { get; set; }

        [Column("id_perusahaan")]
        public int? IdPerusahaan { get; set; }

        // Relasi dengan tb_perusahaan
        [ForeignKey("IdPerusahaan")]
        public virtual Perusahaan? Perusahaan { get; set; }
    }
}
