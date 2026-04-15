namespace MarketHome.Contracts.DTOs
{
    public class ResponseDTO<T>
    {
        public string message { get; set; }
        public bool error { get; set; }
        public T data { get; set; }
    }
}
