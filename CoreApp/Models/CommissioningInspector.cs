using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("commissioning_inspector", Schema = "public")]
    public class CommissioningInspector
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("commisioning_id")]
        [StringLength(255)]
        public string? CommissioningId { get; set; }

        [Column("inspection_date")]
        public DateTime? InspectionDate { get; set; }

        [Column("graduation_date")]
        public DateTime? GraduationDate { get; set; }

        [Column("posittion_team")]
        public string? PositionTeam { get; set; }

        [Column("nik")]
        public string? Nik { get; set; }

        [Column("fullname")]
        [StringLength(255)]
        public string? Fullname { get; set; }

        [Column("department")]
        [StringLength(255)]
        public string? Department { get; set; }

        [Column("company_name")]
        [StringLength(255)]
        public string? CompanyName { get; set; }

        [Column("equipment_stated")]
        public string? EquipmentStated { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
