using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("tb_user_access")]
    public class UserAccess
    {
        [Key]
        [Column("id")]
        public int Id { get; set; } // id (bigint)

        [Column("user_id")]
        public int UserId { get; set; } // user_id (bigint)

        [Column("company_id")]
        public int? CompanyId { get; set; } // company_id (bigint) nullable

        [Column("department_id")]
        public int? DepartmentId { get; set; } // company_id (bigint) nullable
        [NotMapped]
        public string? CompanyName { get; set; }
        [NotMapped]
        public string? CompanyCode { get; set; }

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
