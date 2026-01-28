using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMine.Data; // Pastikan namespace DbContext Anda benar
using MyMine.Models; // Pastikan namespace model Anda benar
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MyMine.Controllers
{
	public class InductionController : Controller
	{
		private readonly AppDBContext _context;

		public InductionController(AppDBContext context)
		{
			_context = context;
		}

		[HttpGet("induction/{id}")]
		public async Task<IActionResult> Index(string id)
		{
			if (!long.TryParse(id, out long permitId))
			{
				return View("Error", new ErrorViewModel { Message = "ID Permit tidak valid." });
			}

			var permit = await _context.tbPermits.FindAsync(permitId);

			if (permit == null)
			{
				return View("Error", new ErrorViewModel { Message = "Data permit tidak ditemukan." });
			}

			var viewModel = new InductionStatusViewModel
			{
				IsCompleted = false
			};

			if (permit.nilai_induksi.HasValue && permit.updated_at.HasValue)
			{
				if (permit.updated_at.Value > DateTime.UtcNow.AddMonths(-3))
				{
					viewModel.IsCompleted = true;
					viewModel.Score = permit.nilai_induksi;
					viewModel.CompletionDate = permit.updated_at;
					viewModel.UserName = permit.nama;
				}
			}

			return View("Index", viewModel);
		}

		[HttpGet("/api/MinePermit/{id}")]
		public async Task<IActionResult> GetMinePermitData(long id)
		{
			var permitData = await _context.tbPermits
				.Where(p => p.id == id)
				.Select(p => new {
					tanggal = p.tanggal,
					nik = p.nik,
					nama = p.nama,
					namaPerusahaan = p.perusahaan,
					departemen = p.departemen,
					posisi = p.posisi,
					jabatan = p.jabatan,
					emailPribadi = p.email_pribadi
				})
				.FirstOrDefaultAsync();

			if (permitData == null)
			{
				return NotFound(new { success = false, message = "Data permit tidak ditemukan." });
			}
			return Ok(permitData);
		}

		// --- PERUBAHAN ROUTE DI SINI ---
		// Route diubah menjadi standar agar mudah dipanggil dari View
		[HttpPost]
		public async Task<IActionResult> UpdateScore()
		{
			string requestBody = await new StreamReader(Request.Body).ReadToEndAsync();
			var data = JObject.Parse(requestBody);
			string permitIdStr = data["permitId"]?.ToString();
			int? nilaiInduksi = data["nilaiInduksi"]?.ToObject<int>();

			if (string.IsNullOrEmpty(permitIdStr) || !long.TryParse(permitIdStr, out long permitId) || !nilaiInduksi.HasValue)
			{
				return BadRequest(new { success = false, message = "Data yang dikirim tidak valid." });
			}

			var permitToUpdate = await _context.tbPermits.FindAsync(permitId);
			if (permitToUpdate == null)
			{
				return NotFound(new { success = false, message = "Permit untuk diupdate tidak ditemukan." });
			}

			permitToUpdate.nilai_induksi = nilaiInduksi.Value;
			permitToUpdate.updated_at = DateTime.UtcNow;

			try
			{
				await _context.SaveChangesAsync();
				return Ok(new { success = true, message = "Skor berhasil diperbarui." });
			}
			catch (DbUpdateException)
			{
				return StatusCode(500, new { success = false, message = "Gagal menyimpan skor ke database." });
			}
		}
	}

	public class InductionStatusViewModel
	{
		public bool IsCompleted { get; set; }
		public long? Score { get; set; }
		public DateTime? CompletionDate { get; set; }
		public string UserName { get; set; }
	}

	public class ErrorViewModel
	{
		public string Message { get; set; }
	}
}
