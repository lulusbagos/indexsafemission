using System.ComponentModel.DataAnnotations;
using CoreApp.Models;

namespace CoreApp.DTO
{
    public class SimperUnitDto
    {
        public string Kendaraan { get; set; } = string.Empty;
        public string KendaraanAkses { get; set; } = string.Empty;
        public string JenisSimper { get; set; } = string.Empty;
        public int JamMin { get; set; }
        public int JamAktual { get; set; }
        public string Akses { get; set; } = string.Empty;
    }

    public class SimperDocDto
    {
        public string DocumentName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Module { get; set; } = "SIMPER";
    }

    public class SimperCreateDto
    {
        public long? Id { get; set; }  // ? NEW: For update existing DRAFT
        public long PermitId { get; set; }
        public string Nomor { get; set; } = string.Empty;
        public string? NomorSim { get; set; }  // ? NEW: Nomor SIM
        public DateTime? Tanggal { get; set; }
        public string Status { get; set; } = StatusApproval.DRAFT;
        public bool Kacamata { get; set; }
        public DateTime? MasaBerlaku { get; set; }  // Masa berlaku SIM
        public DateTime? MasaBerlakuSio { get; set; }  // ? NEW: Masa berlaku SIO
        public string JenisSimper { get; set; } = string.Empty;
        public List<SimperUnitDto> Units { get; set; } = new();
        public List<SimperDocDto> Documents { get; set; } = new();
        public string Session { get; set; } = string.Empty;
    }
}
