using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("districts")]
    public class District
    {
        [Key]
        [Column("id", TypeName = "char(7)")]
        [Required]
        public string? Id { get; set; }

        [Column("regency_id", TypeName = "char(4)")]
        [Required]
        public string? RegencyId { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        public string? Name { get; set; }

        // Navigation property for foreign key relationship
        [ForeignKey("RegencyId")]
        public virtual Regency? Regency { get; set; }
    }
}
