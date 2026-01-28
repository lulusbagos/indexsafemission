namespace CoreApp.DTO
{
    public class ResponseScanDto<T1, T2, T3>
    {
        public T1 Identity { get; set; }
        public T2 Approval { get; set; }
        public T3 Simper { get; set; }
        public string SignCode { get; set; }
        public bool IsError { get; set; }
        public string? Message { get; set; }
    }
}
