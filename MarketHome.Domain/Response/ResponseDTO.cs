namespace MarketHome.Domain.Response
{
    public class ResponseDTO<T>
    {
        public string message { get; set; }
        public bool error { get; set; }
        public T Data { get; set; }
    }
}
