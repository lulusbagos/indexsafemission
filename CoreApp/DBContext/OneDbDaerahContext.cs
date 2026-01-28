using CoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreApp.DBContext
{
    public class OneDbDaerahContext : DbContext
    {
        public OneDbDaerahContext(DbContextOptions<OneDbDaerahContext> options) : base(options) { }

        public DbSet<Province> Provinces { get; set; }
        public DbSet<Regency> Regencies { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Village> Villages { get; set; }
    }
}
