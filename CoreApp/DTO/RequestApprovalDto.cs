using CoreApp.Models;

namespace CoreApp.DTO
{
    public class RequestApprovalDto
    {
        public int? RequestApprovalId { get; set; }
        public string? Nomor { get; set; }
        public string? ReqId { get; set; }
        public DateTime? ReqTime { get; set; }
        public string? Module { get; set; }
        public string? EmployeeId { get; set; }
        public string? RequestStatus { get; set; }
        public string? Notes { get; set; }
        public int? Level { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public int? WorkflowId { get; set; }
        public string? WorkflowName { get; set; }
        public int? DocId { get; set; }
        public string? DocIdString { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? Status { get; set; }
        public string? Pengajuan { get; set; }
        public string? TipePengajuan { get; set; }
        public string? Perusahaan { get; set; }
        public int? IdPerusahaan { get; set; }
        public string? Nik { get; set; }
        public string? Nama { get; set; }
        public int? IdDepartemen { get; set; }
        public string? Departemen { get; set; }
        public string? Jabatan { get; set; }
        public string? Posisi { get; set; }
        public string? ActionBy {  get; set; }
        public string? ActionByName { get; set; }
        public int? CreatedCompanyId { get; set; }
        public int? CreatedDepartmentId { get; set; }
        public DateTime? ActionTime { get; set; }
        public string? PhotoPath { get; set; }
        public bool? IsByDepartment { get; set; }
        public bool? IsCurrentDocument { get; set; }
        public string? EquipmentNo { get; set; }
        public string? StatusApproval { get; set; }
        public bool IsApproveIc { get; set; }
    }
}
