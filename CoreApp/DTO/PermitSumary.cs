namespace CoreApp.DTO
{
    public class PermitSummary
    {
        public int Tahun { get; set; }
        public string PeriodeBulan { get; set; } = "";
        public string NamaBulan { get; set; } = "";
        public int Jumlah { get; set; }
    }

    public class PermitSummaryType
    {
        public string Pengajuan { get; set; } = "";
        public int Tahun { get; set; }
        public string PeriodeBulan { get; set; } = "";
        public string NamaBulan { get; set; } = "";
        public int Jumlah { get; set; }
    }
}
