using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using CoreApp.DTO;

namespace CoreApp.Models
{
    [Table("tb_permit")]
    public class Permit
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("tanggal"), AllowNull]
        public DateTime? Tanggal { get; set; }

        /*[StringLength(20)]*/
        [Column("nomor"), AllowNull]
        public string? Nomor { get; set; }

        [Column("req_id"), AllowNull]
        public string? ReqId { get; set; }

        /*[Required]
        [StringLength(20)]*/
        [Column("status"), AllowNull]
        public string? Status { get; set; }

        /*[Required, StringLength(20), Column("pengajuan")]*/
        [Column("pengajuan"), AllowNull]
        public string Pengajuan { get; set; }

        /*[Required]
        [StringLength(20)]*/
        [Column("tipe_pengajuan"), AllowNull]
        public string? TipePengajuan { get; set; }

        [Column("id_perusahaan"), AllowNull]
        public int? IdPerusahaan { get; set; }

        /*[StringLength(50)]*/
        [Column("perusahaan"), AllowNull]
        public string? Perusahaan { get; set; }

        [NotMapped, AllowNull]
        public string? NamaPerusahaan { get; set; }

        //*[StringLength(30)]
        [Column("nik"), AllowNull]
        public string? Nik { get; set; }

        /*[StringLength(50)]*/
        [Column("nama"), AllowNull]
        public string? Nama { get; set; }

        /*[StringLength(50)]*/
        [Column("email"), AllowNull]
        public string? Email { get; set; }

        [Column("email_pribadi"), AllowNull]
        public string? EmailPribadi { get; set; }

        [Column("id_departemen"), AllowNull]
        public int? IdDepartemen { get; set; }

        /*[StringLength(50)]*/
        [Column("departemen"), AllowNull]
        public string? Departemen { get; set; }

        [Column("id_jabatan"), AllowNull]
        public int? IdJabatan { get; set; }

        /*[StringLength(50)]*/
        [Column("jabatan"), AllowNull]
        public string? Jabatan { get; set; }

        /*[StringLength(50)]*/
        [Column("posisi"), AllowNull]
        public string? Posisi { get; set; }

        [Column("mulai_kerja"), AllowNull]
        public DateTime? MulaiKerja { get; set; }

        [Column("berakhir_kerja"), AllowNull]
        public DateTime? AkhirKerja { get; set; }

        /*[StringLength(20)]*/
        [Column("ktp")]
        public string? Ktp { get; set; }

        [Column("tgl_lahir")]
        public DateTime? TglLahir { get; set; }

        /*[StringLength(20)]*/
        [Column("tmp_lahir")]
        public string? TmpLahir { get; set; }

        /*[StringLength(10)]*/
        [Column("kelamin")]
        public string? Kelamin { get; set; }

        /*[StringLength(255)]*/
        [Column("alamat")]
        public string? Alamat { get; set; }

        /*[StringLength(10)]*/
        [Column("warganegara")]
        public string? Warganegara { get; set; }

        /*[StringLength(50)]*/
        [Column("negara")]
        public string? Negara { get; set; }

        /*[StringLength(50)]*/
        [Column("provinsi")]
        public string? Provinsi { get; set; }

        /*[StringLength(50)]*/
        [Column("kabupaten")]
        public string? Kabupaten { get; set; }

        /*[StringLength(50)]*/
        [Column("kecamatan")]
        public string? Kecamatan { get; set; }

        /*[StringLength(50)]*/
        [Column("kelurahan")]
        public string? Kelurahan { get; set; }

        /*[StringLength(10)]*/
        [Column("agama")]
        public string? Agama { get; set; }

        /*[StringLength(20)]*/
        [Column("pernikahan")]
        public string? Pernikahan { get; set; }

        /*[StringLength(10)]*/
        [Column("darah")]
        public string? Darah { get; set; }

        [Column("pendidikan")]
        public string? Pendidikan { get; set; }

        /*[StringLength(50)]*/
        [Column("no_hp")]
        public string? NoHp { get; set; }

        /*[StringLength(50)]*/
        [Column("no_wa")]
        public string? NoWa { get; set; }

        /*[StringLength(50)]*/
        [Column("kontak_nama")]
        public string? KontakNama { get; set; }

        /*[StringLength(50)]*/
        [Column("kontak_hubungan")]
        public string? KontakHubungan { get; set; }

        /*[StringLength(50)]*/
        [Column("kontak_darurat")]
        public string? KontakDarurat { get; set; }

        /*[Required]*/
        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("ref_id")]
        public int? RefId { get; set; }

        [Column("company_id")]
        public int? CompanyId { get; set; }

        /*[StringLength(255)]*/
        [Column("akses_lokasi"), AllowNull]
        public string? AksesLokasi { get; set; }

        /*[NotMapped]
        public List<int>? listRoleId { get; set; }*/

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("updated_by")]
        public string? UpdatedBy { get; set; }

        [Column("created_company_id")]
        public int? CreatedCompanyId { get; set; }

        [Column("created_department_id")]
        public int? CreatedDepartmentId { get; set; }

        [Column("nilai_induksi")]
        public int? NilaiInduksi { get; set; }

        [Column("tercetak")]
        public int? Tercetak { get; set; }

        [Column("waktu_tercetak")]
        public DateTime? WaktuTercetak { get; set; }

        [Column("deleted_by")]
        public string? DeletedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [NotMapped]
        public string? ApprovedById { get; set; }

        [NotMapped]
        public string? ApprovedByName { get; set; }

        [NotMapped]
        public DateTime? ApprovedByTime { get; set; }

        [NotMapped]
        public string? QrCodeFront { get; set; }

        [NotMapped]
        public string? QrCodeBack { get; set; }

        [NotMapped]
        public EmployeeDto? OneDbEmployee { get; set; }

        [NotMapped]
        public List<Mcu>? OneDbMcus { get; set; }

        [NotMapped]
        public string? InductionLink { get; set; }
    }
}
