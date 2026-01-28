using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("equipment", Schema = "public")]
    public class Equipment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("eqp_number")]
        [StringLength(50)]
        public string? EqpNumber { get; set; }

        [Column("eqp_category")]
        [StringLength(100)]
        public string? EqpCategory { get; set; }

        [Column("eqp_type")]
        [StringLength(100)]
        public string? EqpType { get; set; }

        [Column("eqp_product")]
        [StringLength(100)]
        public string? EqpProduct { get; set; }

        [Column("eqp_model")]
        [StringLength(100)]
        public string? EqpModel { get; set; }

        [Column("chassis_number")]
        [StringLength(100)]
        public string? ChassisNumber { get; set; }

        [Column("engine_number")]
        [StringLength(100)]
        public string? EngineNumber { get; set; }

        [Column("serial_number")]
        [StringLength(100)]
        public string? SerialNumber { get; set; }

        [Column("plate_number")]
        [StringLength(50)]
        public string? PlateNumber { get; set; }

        [Column("eqp_color")]
        [StringLength(50)]
        public string? EqpColor { get; set; }

        [Column("year_production")]
        [StringLength(50)]
        public string? YearProduction { get; set; }

        [Column("company_owner")]
        [StringLength(100)]
        public string? CompanyOwner { get; set; }

        [Column("eqp_status")]
        [StringLength(50)]
        public string? EqpStatus { get; set; }

        [Column("created_by")]
        [StringLength(50)]
        public string? CreatedBy { get; set; }

        [Column("update_by")]
        [StringLength(50)]
        public string? UpdateBy { get; set; }

        [Column("deleted_by")]
        [StringLength(50)]
        public string? DeletedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("update_at")]
        public DateTime? UpdateAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }
}
