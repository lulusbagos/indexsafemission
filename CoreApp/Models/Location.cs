using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("location", Schema = "public")]
    public class Location
    {
        [Key]
        [Column("code")]
        [StringLength(50)]  // Sesuaikan panjang maksimal jika perlu
        public string Code { get; set; }

        [StringLength(255)]
        [Column("location_name")]
        public string LocationName { get; set; }

        [Column("is_active")]
        public bool? IsActive { get; set; }
    }
}
