using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_sim_karyawan")]
    public class SimKaryawan
    {
        [Key]
        [Column("id_sim_kary")]
        public int IdSimKary { get; set; }

        [Required]
        [Column("id_personal")]
        public int IdPersonal { get; set; } = 0;

        [Required]
        [Column("id_sim")]
        public int IdSim { get; set; } = 0;

        [Required]
        [Column("tgl_exp_sim")]
        public DateTime TglExpSim { get; set; } = new DateTime(1970, 1, 1);

        [Required]
        [Column("ket_sim_kary")]
        public string KetSimKary { get; set; } = string.Empty;

        [Required]
        [Column("url_file")]
        public string UrlFile { get; set; } = string.Empty;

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
