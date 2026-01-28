using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_posisi")]
    public class Positions
    {
        [Key]
        [Column("id_posisi")]
        public int IdPosisi { get; set; }

        [Required]
        [Column("posisi", TypeName = "varchar(150)")]
        [StringLength(150)]
        public string? NamaPosisi { get; set; }

        [Required]
        [Column("id_depart", TypeName = "char(5)")]
        [StringLength(5)]
        public string? IdDepart { get; set; } // Catatan: ini disimpan sebagai CHAR, bukan FK int

        [Required]
        [Column("insentif", TypeName = "char(1)")]
        [StringLength(1)]
        public string? Insentif { get; set; }

        [Required]
        [Column("ket_posisi", TypeName = "varchar(1000)")]
        [StringLength(1000)]
        public string? KeteranganPosisi { get; set; }

        [Required]
        [Column("stat_posisi", TypeName = "char(1)")]
        [StringLength(1)]
        public string? StatusPosisi { get; set; }

        [Required]
        [Column("tgl_buat")]
        public DateTime? TanggalBuat { get; set; }

        [Required]
        [Column("tgl_edit")]
        public DateTime? TanggalEdit { get; set; }

        [Required]
        [Column("id_user")]
        public int? IdUser { get; set; }

        [Required]
        [Column("id_perusahaan")]
        public int? IdPerusahaan { get; set; }

        // Jika nanti ada relasi foreign key ke tb_depart atau tb_perusahaan, bisa ditambahkan:
        // [ForeignKey("IdDepart")]
        // public virtual Depart Depart { get; set; }

        // [ForeignKey("IdPerusahaan")]
        // public virtual Perusahaan Perusahaan { get; set; }
    }
}
