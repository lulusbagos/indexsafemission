using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMine.Models 
{
	[Table("tb_permit", Schema = "public")]
	public class TbPermit
	{
		[Key]
		[Column("id")]
		public long id { get; set; }

		[Column("tanggal")]
		public DateTime? tanggal { get; set; }

		[Column("nomor")]
		public string? nomor { get; set; }

		[Column("status")]
		public string? status { get; set; }

		[Column("pengajuan")]
		public string? pengajuan { get; set; }

		[Column("akses_lokasi")]
		public string? akses_lokasi { get; set; }

		[Column("perusahaan")]
		public string? perusahaan { get; set; }

		[Column("nik")]
		public string? nik { get; set; }

		[Column("nama")]
		public string? nama { get; set; }

		[Column("email")]
		public string? email { get; set; }

		[Column("departemen")]
		public string departemen { get; set; }

		[Column("jabatan")]
		public string? jabatan { get; set; }

		[Column("posisi")]
		public string? posisi { get; set; }

		[Column("mulai_kerja")]
		public DateTime? mulai_kerja { get; set; }

		[Column("ktp")]
		public string? ktp { get; set; }

		[Column("tgl_lahir")]
		public DateTime? tgl_lahir { get; set; }

		[Column("tmp_lahir")]
		public string? tmp_lahir { get; set; }

		[Column("kelamin")]
		public string? kelamin { get; set; }

		[Column("alamat")]
		public string? alamat { get; set; }

		[Column("warganegara")]
		public string? warganegara { get; set; }

		[Column("negara")]
		public string? negara { get; set; }

		[Column("provinsi")]
		public string? provinsi { get; set; }

		[Column("kabupaten")]
		public string? kabupaten { get; set; }

		[Column("kecamatan")]
		public string? kecamatan { get; set; }

		[Column("kelurahan")]
		public string? kelurahan { get; set; }

		[Column("agama")]
		public string? agama { get; set; }

		[Column("pernikahan")]
		public string? pernikahan { get; set; }

		[Column("darah")]
		public string? darah { get; set; }

		[Column("no_hp")]
		public string? no_hp { get; set; }

		[Column("no_wa")]
		public string? no_wa { get; set; }

		[Column("kontak_nama")]
		public string? kontak_nama { get; set; }

		[Column("kontak_hubungan")]
		public string? kontak_hubungan { get; set; }

		[Column("kontak_darurat")]
		public string? kontak_darurat { get; set; }

		[Column("employee_id")]
		public string? employee_id { get; set; }

		[Column("ref_id")]
		public long? ref_id { get; set; }

		[Column("company_id")]
		public long? company_id { get; set; }

		[Column("created_by")]
		public string? created_by { get; set; }

		[Column("updated_by")]
		public string? updated_by { get; set; }

		[Column("deleted_by")]
		public string? deleted_by { get; set; }

		[Column("created_at")]
		public DateTime? created_at { get; set; }

		[Column("updated_at")]
		public DateTime? updated_at { get; set; }

		[Column("deleted_at")]
		public DateTime? deleted_at { get; set; }

		[Column("tipe_pengajuan")]
		public string? tipe_pengajuan { get; set; }

		[Column("pendidikan")]
		public string? pendidikan { get; set; }

		[Column("req_id")]
		public string? req_id { get; set; }

		[Column("berakhir_kerja")]
		public DateTime? berakhir_kerja { get; set; }

		[Column("id_perusahaan")]
		public long? id_perusahaan { get; set; }

		[Column("id_departemen")]
		public long? id_departemen { get; set; }

		[Column("email_pribadi")]
		public string? email_pribadi { get; set; }

		[Column("id_jabatan")]
		public long? id_jabatan { get; set; }

		[Column("created_company_id")]
		public long? created_company_id { get; set; }

		[Column("created_department_id")]
		public long? created_department_id { get; set; }

		[Column("nilai_induksi")]
		public long? nilai_induksi { get; set; }

		[Column("tercetak")]
		public long? tercetak { get; set; }

		[Column("waktu_tercetak")]
		public DateTime? waktu_tercetak { get; set; }
	}
}
