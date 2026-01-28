using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    public class VwKaryawan
    {
        public int IdKary { get; set; }
        public int? IdPersonal { get; set; }
        public string? NamaLengkap { get; set; }
        public string? NamaAlias { get; set; }
        public string? NoNik { get; set; }
        public string? NoKk { get; set; }
        public string? NoNpwp { get; set; }
        public string? NoBpjsTk { get; set; }
        public string? NoBpjsKes { get; set; }
        public string? NoKpj { get; set; }
        public string? AlamatKtp { get; set; }
        public string? AlamatDomisili { get; set; }
        public string? EmailPribadi { get; set; }
        public string? EmailKantor { get; set; }
        public string? Hp { get; set; }
        public string? HpKantor { get; set; }
        public string? Depart { get; set; }
        public string? Posisi { get; set; }
        public string? Lokker { get; set; }
        public string? LokkerKode { get; set; }
        public string? LokkerJenis { get; set; }
        public string? LokkerAlamat { get; set; }
        public string? LokkerStatus { get; set; }
        public string? LokkerStatusKode { get; set; }
        public string? Perusahaan { get; set; }
        public string? Pendidikan { get; set; }
        public string? PendidikanJurusan { get; set; }
        public string? PendidikanTahun { get; set; }
        public string? PendidikanSekolah { get; set; }
        public string? Gender { get; set; }
        public string? Agama { get; set; }
        public string? Kewarganegaraan { get; set; }
        public string? StatusNikah { get; set; }
        public string? StatusKaryawan { get; set; }
        public string? StatusKontrak { get; set; }
        public DateTime? TglLahir { get; set; }
        public DateTime? TglMasuk { get; set; }
        public DateTime? TglKeluar { get; set; }
        public string? UrlFoto { get; set; }
        public int? Usia { get; set; }
        public int? LamaBekerja { get; set; }
    }

    [Table("vw_m_prs")]
    public class VwMPrs
    {
        [Key]
        [Column("id_perusahaan")]
        public int IdPerusahaan { get; set; }

        [Column("id_parent")]
        public int IdParent { get; set; }

        [Column("nama_m_perusahaan")]
        [StringLength(200)]
        public string? NamaMPerusahaan { get; set; }

        [Column("kode_perusahaan")]
        [StringLength(100)]
        public string? KodePerusahaan { get; set; }

        [Column("nama_perusahaan")]
        [StringLength(200)]
        public string? NamaPerusahaan { get; set; }

        [Column("id_jenis_perusahaan")]
        public int IdJenisPeusahaan { get; set; }

        [Column("jenis_perusahaan")]
        [StringLength(100)]
        public string? JenisPerusahan { get; set; }
    }
}
