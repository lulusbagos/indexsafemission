using FluentFTP;
using FluentFTP.Exceptions;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace CoreApp.Services
{
    public class FtpService
    {
        private IConfiguration _config;
        private readonly FtpClient _client;

        public FtpService(IConfiguration configuration)
        {
            _config = configuration;
            _client = new FtpClient(_config.GetSection("Ftp:Host").Value, int.Parse(_config.GetSection("Ftp:Port").Value!))
            {
                Credentials = new NetworkCredential(_config.GetSection("Ftp:Username").Value, _config.GetSection("Ftp:Password").Value)
            };
        }

        public async Task ConnectAsync()
        {
            if (!_client.IsConnected)
                _client.Connect();
        }

        public async Task<byte[]> DownloadFileAsync(string remoteFilePath)
        {
            if (!_client.IsConnected)
                _client.Connect();

            string normalizedPath = "/" + remoteFilePath.TrimStart('/');
            using (Stream ftpStream = _client.OpenRead(normalizedPath))
            {
                using (var ms = new MemoryStream())
                {
                    await ftpStream.CopyToAsync(ms);
                    return ms.ToArray();
                }
            }
        }

        public async Task<string[]> ListFilesAsync(string path = "/")
        {
            await ConnectAsync();

            var items = _client.GetListing(path);

            string[] fileNames = new string[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                fileNames[i] = items[i].FullName;
            }

            return fileNames;
        }

        public async Task<bool> FileExistsAsync(string filePath)
        {
            await ConnectAsync();

            string normalizedPath = "/" + filePath.TrimStart('/');

            try
            {
                return _client.FileExists(normalizedPath);
            }
            catch (FtpCommandException ex)
            {
                // File not found di FTP
                if (ex.CompletionCode == "550")
                    return false;

                throw;
            }
            catch (Exception ex)
            {
                // Bisa ditambahkan log jika perlu
                throw new Exception($"Error checking file existence: {ex.Message}", ex);
            }
        }

        public async Task DisconnectAsync()
        {
            if (_client.IsConnected)
                _client.Disconnect();
        }
    }
}
