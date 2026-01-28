using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("tb_user")]
    public class Users
    {
        [Key, Column("id")]
        public int Id { get; set; }
        [Column("fullname")]
        public string? FullName { get; set; }
        [Column("email")]
        public string? Email { get; set; }
        [Column("password")]
        public string? Password { get; set; }
        [Column("employee_id")]
        public string? EmployeeId { get; set; }
        [Column("role_id")]
        public int? RoleId { get; set; }
        [Column("department")]
        public string? Department { get; set; }
        [Column("company_id")]
        public int? CompanyId { get; set; }
        [Column("company_name")]
        public string? CompanyName { get; set; }
        [Column("decript_password")]
        public string? DecriptPassword { get; set; }
        [Column("is_default")]
        public bool? IsDefault { get; set; }
        [NotMapped]
        [Column("role_name")]
        public List<UserRole>? Roles { get; set; }

        [NotMapped]
        public string? Avatar { get; set; }

        [Column("verified_at")]
        public DateTime? VerifiedAt { get; set; }
        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
        [Column("department_id")]
        public int? DepartmentId { get; set; }
        [Column("username")]
        public string? Username { get; set; }
        [Column("profile_photo")]
        public string? ProfilePhoto { get; set; }
    }
}
