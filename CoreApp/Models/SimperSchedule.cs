using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreApp.Models
{
    [Table("tb_simper_schedule", Schema = "public")]
    public class SimperSchedule
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("simper_id")]
        public long SimperId { get; set; }

        [Column("req_id")]
        public string? ReqId { get; set; }

        [Column("employee_id")]
        public string? EmployeeId { get; set; }

        [Column("schedule_date")]
        public DateTime ScheduleDate { get; set; }

        [Column("schedule_time")]
        public TimeSpan ScheduleTime { get; set; }

        [Column("location")]
        public string? Location { get; set; }

        [Column("test_type")]
        public string? TestType { get; set; } // "THEORY", "PRACTICE", "BOTH"

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("status")]
        public string? Status { get; set; } // "SCHEDULED", "COMPLETED", "CANCELLED"

        [Column("result")]
        public string? Result { get; set; } // "PASS", "FAIL", null

        [Column("score_theory")]
        public int? ScoreTheory { get; set; }

        [Column("score_practice")]
        public int? ScorePractice { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_by")]
        public string? UpdatedBy { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
