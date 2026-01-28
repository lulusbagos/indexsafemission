using CoreApp.DTO;
using CoreApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;

namespace MyMine.Controllers
{
    public class AttachmentController : Controller
    {
        IConfiguration configuration;
        public AttachmentController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("Attachment/File/ById/{id}")]
        public async Task<IActionResult> DisplayFile(int id)
        {
            try
            {
                // Ambil base URL dari konfigurasi
                string baseUrl = configuration.GetSection("baseUrl").Value!;
                RestClient client = new RestClient(baseUrl);

                // Membuat permintaan ke API untuk mendapatkan file
                var request = new RestRequest($"/api/Attachment/file/byid/{id}", Method.Get);
                var result = await client.ExecuteAsync(request);
                if (result.IsSuccessful)
                {
                    // Deserialisasi hasil API response
                    var response = JsonConvert.DeserializeObject<ResponseData<PermitDoc>>(result.Content!);

                    // Periksa jika status respons 200 OK dan file ada
                    if (response!.Status == StatusCodes.Status200OK && response.File != null)
                    {
                        var filename = response.Data!.Filename; // Dapatkan filename dari respons API
                        var fileBytes = response.File; // Ambil file dalam bentuk byte array (langsung biner)

                        var fileExtension = Path.GetExtension(filename)!.ToLowerInvariant();
                        string contentType = fileExtension switch
                        {
                            ".jpg" or ".jpeg" => "image/jpeg",
                            ".png" => "image/png",
                            ".pdf" => "application/pdf",
                            _ => "application/octet-stream"
                        };

                        // Menyediakan file sebagai respons
                        return File(fileBytes, contentType, filename); // Kembalikan file untuk ditampilkan atau didownload
                    }
                    else
                    {
                        return NotFound("File not found.");
                    }
                }
                else
                {
                    return NotFound("File not found.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("Attachment/File/ByFilename/{filename}")]
        public async Task<IActionResult> GetFile(string filename)
        {
            try
            {
                string baseUrl = configuration.GetSection("baseUrl").Value!;

                RestClient client = new RestClient(baseUrl!);
                var request = new RestRequest($"/api/Attachment/file/byfilename/{filename}", method: Method.Get);
                var result = await client.ExecuteAsync(request);

                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful && response.RawBytes != null)
                {
                    // Menentukan content type dari file (misalnya gambar atau PDF)
                    //var contentType = response.Headers.FirstOrDefault(h => h.Name.Equals("Content-Type"))?.Value.ToString();
                    var fileExtension = Path.GetExtension(filename).ToLowerInvariant();
                    string contentType = fileExtension switch
                    {
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".png" => "image/png",
                        ".avif" => "image/avif",
                        ".pdf" => "application/pdf",
                        _ => "application/octet-stream"
                    };

                    // Jika tipe konten tidak ada, tentukan default
                    if (string.IsNullOrEmpty(contentType))
                    {
                        contentType = "application/octet-stream";
                    }

                    // Mengembalikan file sebagai response
                    return File(response.RawBytes, contentType, filename);
                }

                return NotFound("File not found or failed to retrieve file from API.");
            }
            catch (Exception ex)
            {
                // Menangani error jika terjadi kesalahan
                return StatusCode(500, new { message = "An error occurred while processing the file.", error = ex.Message });
            }
        }
    }
}
