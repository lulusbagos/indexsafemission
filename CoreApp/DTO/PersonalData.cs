using CoreApp.Models;

namespace CoreApp.DTO
{
    public class PersonalData
    {
        public long? Id { get; set; }  // ✅ Changed from string to long
        public string? Nomor { get; set; }
        public string? NomorSim { get; set; }  // ✅ NEW
        public long? PermitId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Departemen { get; set; }
        public string? Status { get; set; }
        public DateTime? Tanggal { get; set; }
        public DateTime? MasaBerlaku { get; set; }  // Masa berlaku SIM
        public DateTime? MasaBerlakuSio { get; set; }  // ✅ NEW
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? Kendaraan { get; set; }
        public bool? kacamata { get; set; }
        public string? Akses { get; set; }
        public string? jenis_simper { get; set; }
        public int? JamAktual { get; set; }
        public int? JamMin { get; set; }
    }
}