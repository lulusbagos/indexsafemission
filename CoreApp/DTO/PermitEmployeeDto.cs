using System;

namespace CoreApp.DTO
{
    public class PermitEmployeeDto
    {
        public int Id { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? Nomor { get; set; }
        public string? Pengajuan { get; set; }
        public string? NIK { get; set; }
        public string? Nama { get; set; }
        public string? Perusahaan { get; set; }
        public string? Departemen { get; set; }
        public int? CreatedCompanyId { get; set; }
        public int? CreatedDepartmentId { get; set; }
    }
}
