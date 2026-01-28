namespace CoreApp.DTO
{
    public class ParameterRequest
    {
        public int? DocId { get; set; }
        public string? DocIdString { get; set; }
        public string? Nomor { get; set; }
        public string? ReqId { get; set; }
        public string? ReqStatus { get; set; }
        public string? Module { get; set; }
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public int? DepartmentId { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int? SignatureId { get; set; }
        public string? RequestStatus { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionByName { get; set; }
        public int? RoleId { get; set; }
        public List<int>? RoleIds { get; set; }
        public string? Notes { get; set; }
        public int? SessionId { get; set; }
        public int? CreatedCompanyId { get; set; }
        public int? CreatedDepartmentId { get; set; }
        public int? RevisionToRoleId { get; set; }
        public int? Limit { get; set; }
        public int? Year { get; set; }
    }
}
