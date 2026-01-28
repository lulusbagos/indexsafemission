using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyMine.Models;
using Npgsql;
namespace MyMine.Data
{
	public class AppDBContext : DbContext
	{
		public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
		{
		}

		public DbSet<TbPermit> tbPermits { get; set; }


		// DIPERBARUI: Menambahkan konfigurasi eksplisit menggunakan Fluent API
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);


			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<TbPermit>(entity =>
			{
				entity.HasKey(e => e.id);
			});
		}
	}
}
