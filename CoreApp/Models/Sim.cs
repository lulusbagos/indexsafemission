using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_sim")]
    public class Sim
    {
        [Key]
        [Column("id_sim")]
        public int IdSim { get; set; }

        [Required]
        [Column("sim")]
        [StringLength(50)]
        public string SimValue { get; set; } = string.Empty;

        [Required]
        [Column("ket_sim")]
        public string KetSim { get; set; } = string.Empty;

        [Required]
        [Column("stat_sim")]
        [StringLength(1)]
        public string StatSim { get; set; } = "T";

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
