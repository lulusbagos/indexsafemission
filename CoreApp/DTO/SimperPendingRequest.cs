using System.ComponentModel.DataAnnotations;

namespace CoreApp.DTO
{
    public class SimperPendingRequest
    {
        [Required]
        public string? Session { get; set; }

        public string? Term { get; set; }
        public string? Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 15;
    }
}
