using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("tb_mcu_jenis")]
    public class TbMcuJenis
    {
        [Key]
        [Column("id_mcu_jenis")]
        public int IdMcuJenis { get; set; }

        [Required]
        [Column("mcu_jenis")]
        public string? McuJenis { get; set; }

        [Required]
        [Column("stat_mcu_jenis")]
        [StringLength(1)]
        public string StatMcuJenis { get; set; } = "T";

        [Required]
        [Column("tgl_buat")]
        public DateTime TglBuat { get; set; } = new DateTime(1970, 1, 1);

        [Required]
        [Column("tgl_edit")]
        public DateTime TglEdit { get; set; } = new DateTime(1970, 1, 1);

        [Required]
        [Column("id_user")]
        public int IdUser { get; set; }
    }
}
