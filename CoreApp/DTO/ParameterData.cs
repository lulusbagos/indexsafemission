namespace CoreApp.DTO
{
    public class ParameterData
    {
        public string FileFor { get; set; }
        public string Module { get; set; }
        public string Data { get; set; }
        public IFormFile File { get; set; }
    }
}
