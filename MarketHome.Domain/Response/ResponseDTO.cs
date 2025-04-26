namespace MarketHome.Domain.Response
{
    public class ResponseDTO
    {
        public string message { get; set; }
        public bool error { get; set; }
        public object? Data { get; set; }
    }
}
