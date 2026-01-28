using CoreApp.Models;

namespace CoreApp.DTO
{
    public class ParameterApproval
    {
        public int DocId { get; set; }
        public List<int>? ListRole { get; set; }
        public RequestApproval? RequestApproval { get; set; }
    }
}
