using System;

namespace CoreApp.DTO
{
    public class SimperPendingItemDto
    {
        public int Id { get; set; }
        public string? ReqId { get; set; }
        public string? Nomor { get; set; }
        public string? NIK { get; set; }
        public string? Nama { get; set; }
        public string? Perusahaan { get; set; }
        public string? Departemen { get; set; }
        public string? ReqStatus { get; set; }
        public DateTime? ReqTime { get; set; }
        public int? LevelApproval { get; set; }
        public string? Notes { get; set; }
        public string? ActionByName { get; set; }
    }
}
