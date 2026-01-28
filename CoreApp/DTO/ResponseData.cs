using Microsoft.AspNetCore.Mvc;

namespace CoreApp.DTO
{
    public class ResponseData<T>
    {
        public int Status { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public string? Token { get; set; }
        public byte[]? File { get; set; }
        public int Total {  get; set; }
        public bool IsError { get; set; }
    }
}
