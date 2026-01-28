using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_simper_unit", Schema = "public")]
    public class SimperUnit
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("simper_id")]
        public long? SimperId { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("kendaraan")]
        public string? Kendaraan { get; set; }

        [Column("jenis_simper")]
        public string? jenis_simper { get; set; }

        [Column("kewenangan")]
        public string? Kewenangan { get; set; }

        [Column("jam_min")]
        public int JamMin { get; set; }

        [Column("jam_aktual")]
        public int JamAktual { get; set; }

        [NotMapped]
        public string? Akses { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("updated_by")]
        public string? UpdatedBy { get; set; }

        [Column("deleted_by")]
        public string? DeletedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [NotMapped]
        public string? Nomor { get; set; }

        [NotMapped]
        public string? EmployeeId { get; set; }
    }
}
