using CoreApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiMyMine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FtpController : ControllerBase
    {
        private readonly FtpService _ftpService;
        private IConfiguration _config;

        public FtpController(IConfiguration config)
        {
            _ftpService = new FtpService(config);
            _config = config;
        }

        [Authorize]
        [HttpGet("list")]
        public async Task<IActionResult> ListFiles()
        {
            var files = await _ftpService.ListFilesAsync();
            return Ok(files);
        }

        [Authorize]
        [HttpGet("download")]
        public async Task<IActionResult> DownloadFile([FromQuery] string path)
        {
            var fileBytes = await _ftpService.DownloadFileAsync(path);
            string contentType = "application/octet-stream";

            if (path.EndsWith(".pdf"))
                contentType = "application/pdf";
            else if (path.EndsWith(".png"))
                contentType = "image/png";
            else if (path.EndsWith(".jpg") || path.EndsWith(".jpeg"))
                contentType = "image/jpeg";

            return File(fileBytes, contentType, System.IO.Path.GetFileName(path));
        }

        [Authorize]
        [HttpGet("view/{path}")]
        public async Task<IActionResult> ViewFile(string path)
        {
            path = path.Replace("~", "/");
            var fileBytes = await _ftpService.DownloadFileAsync(path);

            string contentType = "application/octet-stream";

            if (path.EndsWith(".pdf"))
                contentType = "application/pdf";
            else if (path.EndsWith(".png"))
                contentType = "image/png";
            else if (path.EndsWith(".jpg") || path.EndsWith(".jpeg"))
                contentType = "image/jpeg";

            return File(fileBytes, contentType);
        }

        [Authorize]
        [HttpGet("exists")]
        public async Task<IActionResult> FileExists([FromQuery] string path)
        {
            try
            {
                path = path.Replace("~", "/"); // atau sesuai normalisasi path kamu
                bool exists = await _ftpService.FileExistsAsync(path);
                return Ok(new { exists });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
