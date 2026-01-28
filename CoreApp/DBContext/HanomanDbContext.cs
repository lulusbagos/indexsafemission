using CoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreApp.DBContext
{
    public class HanomanDbContext : DbContext
    {
        public DbSet<Karyawan> Karyawans { get; set; }
        public DbSet<Perusahaan> Perusahaans { get; set; }
        public DbSet<TempTable> TempTables { get; set; }
        public HanomanDbContext(DbContextOptions<HanomanDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Karyawan>(entity =>
            {
                entity.HasKey(e => e.NoNik);
            });
            // Mengatur semua kolom menjadi nullable secara global
            modelBuilder.Entity<Karyawan>(entity =>
            {
                foreach (var property in entity.Metadata.GetProperties())
                {
                    if (property.Name != "NoNik")
                    {
                        property.IsNullable = true; // Mengatur semua kolom agar nullable
                    }
                    
                }
            });
        }
    }
}
