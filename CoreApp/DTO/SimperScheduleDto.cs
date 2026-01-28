namespace CoreApp.DTO
{
    public class SimperScheduleDto
    {
        public long? Id { get; set; }
        public long SimperId { get; set; }
        public string? ReqId { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Nik { get; set; }
        public string? Department { get; set; }
        public string? Company { get; set; }
        public DateTime ScheduleDate { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public string? Location { get; set; }
        public string? TestType { get; set; }
        public string? Notes { get; set; }
        public string? Status { get; set; }
        public string? Result { get; set; }
        public int? ScoreTheory { get; set; }
        public int? ScorePractice { get; set; }
        public string? JenisSimper { get; set; }
        public string? Kendaraan { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class CreateScheduleDto
    {
        public long SimperId { get; set; }
        public string? ReqId { get; set; }
        public DateTime ScheduleDate { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public string? Location { get; set; }
        public string? TestType { get; set; }
        public string? Notes { get; set; }
        public string? Session { get; set; }
    }

    public class UpdateScheduleResultDto
    {
        public long Id { get; set; }
        public string? Result { get; set; }
        public int? ScoreTheory { get; set; }
        public int? ScorePractice { get; set; }
        public string? Notes { get; set; }
        public string? Session { get; set; }
    }

    public class CalendarEventDto
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }
        public string? TextColor { get; set; }
        public object? ExtendedProps { get; set; }
    }
}
