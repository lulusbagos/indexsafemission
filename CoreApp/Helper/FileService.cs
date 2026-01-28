namespace CoreApp.Helper
{
    public class FileService
    {
        public byte[] ConvertToByteArray(IFormFile file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file), "File cannot be null.");
            }

            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    file.CopyTo(memoryStream);
                    return memoryStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error while converting the file to a byte array.", ex);
            }
        }

        public static async Task<bool> DeleteFile(string filePath)
        {
            try
            {
                // Cek apakah file ada
                if (File.Exists(filePath))
                {
                    // Menghapus file
                    File.Delete(filePath);
                    return true;
                }
                else
                {
                    // File tidak ditemukan
                    Console.WriteLine("File not found.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Tangani error yang terjadi
                Console.WriteLine($"Error while deleting file: {ex.Message}");
                return false;
            }
        }
    }
}
