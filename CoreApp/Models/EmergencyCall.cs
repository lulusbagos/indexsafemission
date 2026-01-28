using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_ec")]
    public class EmergencyCall
    {
        [Key]
        [Column("id_ec")]
        public int IdEc { get; set; }

        [Required]
        [Column("id_personal")]
        public int IdPersonal { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nama_ec")]
        public string NamaEc { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Column("hp_ec")]
        public string HpEc { get; set; } = "0";

        [Required]
        [StringLength(20)]
        [Column("hp_ec_2")]
        public string HpEc2 { get; set; } = "0";

        [Required]
        [StringLength(100)]
        [Column("relasi_ec")]
        public string RelasiEc { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        [Column("ket_ec")]
        public string KetEc { get; set; } = string.Empty;

        [Required]
        [Column("stat_ec")]
        [StringLength(1)]
        public string StatEc { get; set; } = "T";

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
