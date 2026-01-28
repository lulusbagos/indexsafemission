using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("regencies")]
    public class Regency
    {
        [Key]
        [Column("id", TypeName = "char(4)")]
        [Required]
        public string? Id { get; set; }

        [Column("province_id", TypeName = "char(2)")]
        [Required]
        public string? ProvinceId { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        public string? Name { get; set; }

        // Navigation property ke Province (relasi many-to-one)
        [ForeignKey("ProvinceId")]
        public virtual Province? Province { get; set; }

        // Navigation property ke Districts (relasi one-to-many)
        public virtual ICollection<District>? Districts { get; set; }
    }
}
