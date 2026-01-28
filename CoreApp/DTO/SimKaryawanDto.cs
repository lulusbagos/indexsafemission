namespace CoreApp.DTO
{
    public class SimKaryawanDto
    {
        public int Id { get; set; }
        public int SimId { get; set; }
        public int? PersonalId { get; set; }
        public string? TypeSim { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public string? Description { get; set; }
        public string? UrlFile { get; set; }
        public string? UrlFilePath { get; set; }
    }

}
