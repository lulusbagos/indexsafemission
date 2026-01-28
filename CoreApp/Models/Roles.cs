using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_role")]
    public class Roles
    {
        [Key]
        [Column("id")]
        public int Id { get; set; } // id (bigint)

        [Required]
        [Column("role_name")]
        [StringLength(50)] // Batas panjang untuk nama role (50 karakter)
        public string? RoleName { get; set; } // role_name (character varying(50))

        [Column("is_contractor")]
        public bool? IsContractor { get; set; }

        [Column("role_level")]
        public string? RoleLevel { get; set; }

        [Column("role_position")]
        public int? RolePosition { get; set; }

        [Column("created_by")]
        public long? CreatedBy { get; set; } // created_by (bigint) nullable

        [Column("updated_by")]
        public long? UpdatedBy { get; set; } // updated_by (bigint) nullable

        [Column("deleted_by")]
        public long? DeletedBy { get; set; } // deleted_by (bigint) nullable

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; } // created_at (timestamp without time zone) nullable

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; } // updated_at (timestamp without time zone) nullable

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; } // deleted_at (timestamp without time zone) nullable
    }
}
