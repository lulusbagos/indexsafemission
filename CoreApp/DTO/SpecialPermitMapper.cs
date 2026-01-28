using CoreApp.Models;

namespace CoreApp.DTO
{
    public class SpecialPermitMapper
    {
        public SpecialPermit? SpecialPermit { get; set; }
        public List<RequirementsJobQuetion>? Questions { get; set; }
        public List<RequirementsJobAnswer>? Answers { get; set; }
        public List<SpecialPermitDoc>? SpecialPermitDocs { get; set; }
    }
}
