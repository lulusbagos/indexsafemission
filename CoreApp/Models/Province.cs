using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("provinces")]
    public class Province
    {
        [Key]
        [Column("id", TypeName = "char(2)")]
        [Required]
        public string? Id { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        public string? Name { get; set; }

        // Navigation property ke Regencies
        public virtual ICollection<Regency>? Regencies { get; set; }
    }
}
