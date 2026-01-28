namespace CoreApp.DTO
{
    public class SimperJoin
    {
        public long Id { get; set; }  // Changed from string to long to match Simper.Id
        public int? PermitId { get; set; }
        public string? Nomor { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? Nik { get; set; }
        public string? Status { get; set; }
        public string? Departemen { get; set; }
        public string? Perusahaan { get; set; }
        public string? Nama { get; set; }
    }
}