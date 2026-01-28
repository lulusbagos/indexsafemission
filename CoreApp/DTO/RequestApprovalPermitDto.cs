namespace CoreApp.DTO
{
    public class RequestApprovalPermitDto
    {
        public long RequestApprovalId { get; set; }
        public string? Nomor { get; set; }
        public string? ReqId { get; set; }
        public DateTime? ReqTime { get; set; }
        public string? Module { get; set; }
        public string? EmployeeId { get; set; }
        public string? RequestStatus { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }

        public int PermitId { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? PermitNomor { get; set; }
        public string? Status { get; set; }
        public string? Pengajuan { get; set; }
        public string? TipePengajuan { get; set; }
        public string? Perusahaan { get; set; }
        public string? Nik { get; set; }
        public string? Nama { get; set; }
        public string? Departemen { get; set; }
    }
}
