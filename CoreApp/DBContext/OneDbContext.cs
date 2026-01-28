using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreApp.DBContext
{
    public class OneDbContext : DbContext
    {
        public OneDbContext(DbContextOptions<OneDbContext> options) : base(options) { }

        public DbSet<Personal> Personals { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeNonActive> EmployeeNonActives { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Religion> Religions { get; set; }
        public DbSet<Perusahaan> Perusahaans { get; set; }
        public DbSet<MPerusahaan> MPerusahaans { get; set; }
        public DbSet<VwMPrs> VwMPrs { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Levels> Levels { get; set; }
        public DbSet<Positions> Positions { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<EmergencyCall> EmergencyCalls { get; set; }
        public DbSet<POH> POHs { get; set; }
        public DbSet<MaritalStatus> MaritalStatuses { get; set; }
        public DbSet<Mcu> Mcus { get; set; }
        public DbSet<TbMcuJenis> McuJenis { get; set; }
        public DbSet<Sim> Sims { get; set; }
        public DbSet<SimKaryawan> SimKaryawans { get; set; }
        public DbSet<Violation> Violations { get; set; }
        public DbSet<ViolationMaster> ViolationMasters { get; set; }
    }
}
