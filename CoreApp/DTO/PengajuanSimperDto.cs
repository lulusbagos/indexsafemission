namespace CoreApp.DTO
{
    public class PengajuanSimperDto
    {
        public string Id { get; set; } = string.Empty;
        public string? ReqId { get; set; }
        public long? PermitId { get; set; }
        public string? Nomor { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? Status { get; set; }
        public string? JenisSimper { get; set; }
        public string? Departemen { get; set; }
        public string? Kendaraan { get; set; }
        public string? Akses { get; set; }
        public string? CurrentStatus { get; set; }
        public int? CurrentLevel { get; set; }
        public bool? IsRejected { get; set; }
        public string? LastActionBy { get; set; }
        public string? LastActionByName { get; set; }
        public DateTime? LastActionTime { get; set; }
        public string? LastActionNotes { get; set; }
        public string? WorkflowName { get; set; }
        public DateTime? NotificationTime { get; set; }
        public string? NotificationTitle { get; set; }
        public string? NotificationDescription { get; set; }
        public List<SimperTimelineDto> Timeline { get; set; } = new();
    }

    public class SimperTimelineDto
    {
        public string? ReqId { get; set; }
        public int? Level { get; set; }
        public string? Status { get; set; }
        public string? ActionByName { get; set; }
        public string? ActionBy { get; set; }
        public DateTime? ActionTime { get; set; }
        public string? Notes { get; set; }
        public string? WorkflowName { get; set; }
    }
}
