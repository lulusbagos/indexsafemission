namespace CoreApp.DTO
{
    public class McuDto
    {
        public int IdMcu { get; set; }
        public int IdPersonal { get; set; }
        public int? IdMcuJenis { get; set; }
        public DateTime? TglMcu { get; set; }
        public string? KetMcu { get; set; }
        public string? HasilFollowUp { get; set; }
        public DateTime? TglFollowUp { get; set; }
        public DateTime? TglAkhir { get; set; }
        public string? UrlFile { get; set; }
        public string? StatMcu { get; set; }
        public DateTime? TglBuat { get; set; }
        public DateTime? TglEdit { get; set; }
        public int IdPerusahaan { get; set; }
        public string? UrlPath {  get; set; }
    }
}
