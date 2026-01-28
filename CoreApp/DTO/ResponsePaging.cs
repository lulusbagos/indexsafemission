namespace CoreApp.DTO
{
    public class ResponsePaging<T>
    {
        public int Draw { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
        public bool IsError { get; set; }
    }
}
