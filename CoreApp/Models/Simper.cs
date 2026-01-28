using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace CoreApp.Models
{
    [Table("tb_simper", Schema = "public")]
    public class Simper
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("permit_id")]
        public long? PermitId { get; set; }

        [Column("tanggal")]
        public DateTime? Tanggal { get; set; }

        [Column("nomor")]
        public string? Nomor { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("nomor_sim")]
        public string? NomorSim { get; set; }

        [Column("masa_berlaku")]
        public DateTime? MasaBerlaku { get; set; }

        [Column("masa_berlaku_sio")]
        public DateTime? MasaBerlakuSio { get; set; }

        [Column("kacamata")]
        public bool? Kacamata { get; set; }

        [Column("nilai_praktek")]
        public int? NilaiPraktek { get; set; }

        [Column("nilai_teori")]
        public int? NilaiTeori { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("ref_id")]
        public long? RefId { get; set; }

        [Column("company_id")]
        public long? CompanyId { get; set; }

        [Column("departemen")]
        public string? Departemen { get; set; }

        [Column("jenis_simper")]
        public string? JenisSimper { get; set; }

        [JsonProperty("reqId")]
        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("ketentuan_hauling")]
        public bool? KetentuanHauling { get; set; }

        [Column("tes_simper")]
        public bool? TesSimper { get; set; }

        [Column("praktek_simper")]
        public bool? PraktekSimper { get; set; }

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
    }
}
