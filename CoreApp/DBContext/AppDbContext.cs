using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreApp.DBContext
{
    public class AppDbContext : DbContext
    {        
        public DbSet<Users> Users { get; set; }
        public DbSet<UserAccess> UserAccesses { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Permit> Permits { get; set; }
        // public DbSet<PermitSummary> PermitSummaries { get; set; }
        public DbSet<PermitDoc> PermitDocs { get; set; }
        public DbSet<Simper> Simpers { get; set; }
        public DbSet<SimperDoc> SimperDocs { get; set; }
        public DbSet<SimperUnit> SimperUnit { get; set; }
        public DbSet<SimperSchedule> SimperSchedules { get; set; }
        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<RequestApproval> RequestApprovals { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<EmployeeCard> EmployeeCards { get; set; }
        public DbSet<Commissioning> Commissionings { get; set; }
        public DbSet<CommissioningInspector> CommissioningInspectors { get; set; }
        public DbSet<CommissioningDoc> CommissioningDocs { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<SpecialPermit> SpecialPermits { get; set; }
        public DbSet<SpecialPermitDoc> SpecialPermitDocs { get; set; }
        public DbSet<RequirementsJobQuetion> RequirementsJobQuetions { get; set; }
        public DbSet<RequirementsJobAnswer> RequirementsJobAnswers { get; set; }
        public DbSet<EmployeeMcu> EmployeeMcus { get; set; }
        public DbSet<VwReportApproval> VwReportApprovals { get; set; }
        public DbSet<VwMSimper> VwMSimpers { get; set; }
        public DbSet<VwTSimperUnit> VwTSimperUnits { get; set; }
        public DbSet<VwRSimperDoc> VwRSimperDocs { get; set; }
        public DbSet<VwRSimperApprovalFlow> VwRSimperApprovalFlows { get; set; }
        public DbSet<VwMSimperWorkflow> VwMSimperWorkflows { get; set; }
        public DbSet<VwPengajuanSimper> VwPengajuanSimpers { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
            modelBuilder.Entity<UserAccess>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
            modelBuilder.Entity<VwPengajuanSimper>(entity =>
            {
                entity.HasNoKey();
            });
        }
    }
}
