namespace MarketHome.Contracts.DTOs.Response
{

    public class ErrorDto
    {
        public string Code { get; init; } = default!;
        public string Description { get; init; } = default!;
    }

}
