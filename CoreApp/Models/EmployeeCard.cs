using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoreApp.Models
{
    [Table("employee_card", Schema = "public")] // Menentukan nama tabel dan skema di database
    public class EmployeeCard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")] // Menentukan nama kolom yang sesuai di tabel
        public Guid Id { get; set; }

        [Column("nik")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? Nik { get; set; }

        [Column("fullname")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? Fullname { get; set; }

        [Column("id_card_photo_scan")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? IdCardPhotoScan { get; set; }

        [Column("id_card_photo")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? IdCardPhoto { get; set; }

        [Column("simper_card_photo")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? SimperCardPhoto { get; set; }

        [Column("created_by")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? CreatedBy { get; set; }

        [Column("created_at")] // Menentukan nama kolom yang sesuai di tabel
        public DateTime? CreatedAt { get; set; } // Tipe data 'time without time zone'

        [Column("updated_by")] // Menentukan nama kolom yang sesuai di tabel
        [StringLength(255)] // Menyesuaikan dengan tipe data 'character varying'
        public string? UpdatedBy { get; set; }

        [Column("updated_at")] // Menentukan nama kolom yang sesuai di tabel
        public DateTime? UpdatedAt { get; set; } // Tipe data 'time without time zone'
    }
}
