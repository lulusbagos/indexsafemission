using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using DinkToPdf;
using DinkToPdf.Contracts;
using CoreApp.Helper;
using System.Text.Json;
using MyMine.Models;
using Microsoft.Extensions.Options;
using MyMine.Middlewares;
using Microsoft.EntityFrameworkCore; // <-- TAMBAHKAN USING INI
using MyMine.Data; // <-- TAMBAHKAN USING INI

var builder = WebApplication.CreateBuilder(args);

var context = new CustomAssemblyLoadContext();
context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "DinkToPdf", "libwkhtmltox.dll"));

// Register DinkToPdf
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));


builder.Services.AddControllers().AddJsonOptions(options =>
{
	options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- TAMBAHKAN KODE DI BAWAH INI ---
// Mendaftarkan AppDBContext untuk koneksi ke PostgreSQL
builder.Services.AddDbContext<AppDBContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// ------------------------------------

// Menambahkan session
builder.Services.AddDistributedMemoryCache(); // Menyimpan session di memory
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromDays(10); // Session berakhir setelah 10 hari
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAllOrigins",
		policy => policy.AllowAnyOrigin()
						.AllowAnyMethod()
						.AllowAnyHeader());
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

// Middleware untuk menggunakan session
app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseMiddleware<UserSessionMiddleware>();
app.UseAuthorization();

// Menyesuaikan rute untuk controller Auth
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Auth}/{action=Index}/{id?}");

app.Run();