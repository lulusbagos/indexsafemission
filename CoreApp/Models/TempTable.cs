using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("temp_table", Schema = "public")]
    public class TempTable
    {
        [Key]
        [StringLength(20)]
        [Column("nik")]
        public string Nik { get; set; }

        [StringLength(20)]
        [Column("fullname")]
        public string Fullname { get; set; }
    }
}
