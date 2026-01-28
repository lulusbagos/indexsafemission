using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("villages")]
    public class Village
    {
        [Key]
        [Column("id", TypeName = "char(10)")]
        [Required]
        public string? Id { get; set; }

        [Column("district_id", TypeName = "char(7)")]
        [Required]
        public string? DistrictId { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        public string? Name { get; set; }

        // Navigation property ke District (many-to-one)
        [ForeignKey("DistrictId")]
        public virtual District? District { get; set; }
    }
}
