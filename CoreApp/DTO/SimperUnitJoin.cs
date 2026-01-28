namespace CoreApp.DTO
{
    public class SimperUnitJoin
    {
        public string? Id { get; set; }
        public string? SimperId { get; set; }
        public string? IdSimperUnit { get; set; }
        public string? Nomor { get; set; }
        public string? ReqId { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? Status { get; set; }
        public DateTime? MasaBerlaku { get; set; }  // Tambahkan jika dibutuhkan
        public string? Kacamata { get; set; }  // Tambahkan jika dibutuhkan
        public string? EmployeeId { get; set; }  // Tambahkan jika dibutuhkan
        public string? RefId { get; set; }  // Tambahkan jika dibutuhkan
        public string? CompanyId { get; set; }  // Tambahkan jika dibutuhkan
        public string? Kendaraan { get; set; }
        public string? JenisSimper { get; set; }
        public int? JamMin { get; set; }
        public int? JamAktual { get; set; }
        public string? Akses { get; set; }
    }
}
