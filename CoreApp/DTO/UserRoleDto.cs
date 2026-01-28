namespace CoreApp.DTO
{
    public class UserRoleDto
    {
        public int Id { get; set; }
        public string? EmployeeId { get; set; }
        public string FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? Department {  get; set; }
        public string? CompanyName { get; set; }
        public int? WorkflowId { get; set; }
        public string? WorkflowName { get; set; }
        public string? ModuleId { get; set; }
        public string? ModuleName { get; set; }
    }
}
