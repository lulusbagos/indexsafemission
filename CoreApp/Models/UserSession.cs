namespace CoreApp.Models
{
    public class UserSession
    {
        public int? ActiveRoleId { get; set; }
        public string? ActiveRoleName { get; set; }
        public int? ActiveCompanyId { get; set; }
        public int? ActiveDepartmentId { get; set; }
        public Users? Users { get; set; }
        public List<UserRole>? Roles { get; set; }
        public List<UserAccess>? Accesses { get; set; }
        public bool IsDefaultPassword {  get; set; } 
    }
}
