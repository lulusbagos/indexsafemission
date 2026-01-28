using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("vw_t_simper_unit", Schema = "public")]
    public class VwTSimperUnit
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("simper_id")]
        public string? SimperId { get; set; }

        [Column("kendaraan")]
        public string? Kendaraan { get; set; }

        [Column("kewenangan")]
        public string? Kewenangan { get; set; }

        [Column("jam_min")]
        public int? JamMin { get; set; }

        [Column("jam_aktual")]
        public int? JamAktual { get; set; }

        [Column("jenis_simper")]
        public string? JenisSimper { get; set; }

        [Column("simper_status")]
        public string? SimperStatus { get; set; }

        [Column("permit_id")]
        public long? PermitId { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }
    }
}
