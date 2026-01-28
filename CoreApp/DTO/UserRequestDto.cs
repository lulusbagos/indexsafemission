namespace CoreApp.DTO
{
    public class UserRequestDto
    {
        public string? EmployeeId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }        
        public string? Password { get; set; }
        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
        public int? RoleId { get; set; }
        public string? Department { get; set; }
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
    }
}
