using CoreApp.Models;
using System.Net.Mail;

namespace CoreApp.DTO
{
    public class RequestResponse<T1, T2, T3, T4>
    {
        public T1? Request { get; set; }
        public T2? Data { get; set; }
        public T3? Attachment { get; set; }
        public T4? Others { get; set; }
    }
}
