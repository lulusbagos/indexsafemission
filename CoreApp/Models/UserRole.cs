using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("tb_user_role", Schema = "public")]
    public class UserRole
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [Column("role_id")]
        public int? RoleId { get; set; }
        [NotMapped]
        public string? RoleName { get; set; }
    }
}
