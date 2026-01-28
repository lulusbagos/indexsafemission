using CoreApp.Models;

namespace CoreApp.DTO
{
    public class PagingData
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int Draw { get; set; } = 1;
        public string? Search { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? EmployeeId { get; set; }
        public bool? Status { get; set; }
        public string? ReqStatus { get; set; }
        public string? Session { get; set; }
        public string? Department { get; set; }
        public int? CompanyId { get; set; }
        public int? ReqRoleId { get; set; }
        public int? CreatedCompanyId { get; set; }
        public int? CreatedDepartmentId { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }
}
