using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("notification")]
    public class Notification
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("title")]
        public string? Title { get; set; }
        [Column("description")]
        public string? Description { get; set; }
        [Column("for_role_id")]
        public int? RoleId { get; set; }
        [Column("for_employee_id")]
        public string? EmployeeId { get; set; }
        [NotMapped]
        public string? DocName { get; set; }
        [Column("priority_type")]
        public string? PriorityType { get; set; }
        [Column("is_read")]
        public bool? IsRead { get; set; }
        [Column("read_by")]
        public string? ReadBy { get; set; }
        [Column("read_at")]
        public DateTime? ReadAt { get; set; }
        [Column("cretaed_by")]
        public string? CreatedBy { get; set; }
        [Column("created_name")]
        public string? CreatedName { get; set; }
        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
        [Column("request_approval_id")]
        public int? ReqAppovalId { get; set; }
        [Column("doc_id")]
        public int? DocId { get; set; }
        [Column("req_id")]
        public string? ReqId { get; set; }
        [Column("created_company_id")]
        public int? CreatedCompanyId { get; set; }
        [Column("created_department_id")]
        public int? CreatedDepartmentId { get; set; }
        [NotMapped]
        public string? Module { get; set; }

        public Notification() { }

        // Konstruktor untuk menyalin data
        public Notification(Notification other)
        {
            Id = other.Id;
            Title = other.Title;
            Description = other.Description;
            EmployeeId = other.EmployeeId;
            PriorityType = other.PriorityType;
            ReadAt = other.ReadAt;
            ReadBy = other.ReadBy;
            ReqAppovalId = other.ReqAppovalId;
            IsRead = other.IsRead;
            RoleId = other.RoleId;
            ReqId = other.ReqId;
            Module = other.Module;
            CreatedCompanyId = other.CreatedCompanyId;
            CreatedDepartmentId = other.CreatedDepartmentId;
        }
    }

    public class NotificationPriority
    {
        public static readonly string RELAX = "RELAX";
        public static readonly string NORMAL = "NORMAL";
        public static readonly string URGENT = "URGENT";
    }
}
