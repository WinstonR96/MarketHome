namespace MarketHome.Contracts.DTOs.Request
{
    public class LogMarketDTO
    {
        public long Id { get; set; }

        public string Month { get; set; } = null!;

        public string Year { get; set; } = null!;

        public string Quincena { get; set; } = null!;

        public string Description { get; set; } = null!;

        public long IdProduct { get; set; }

        public ProductDTO Product { get; set; }

        public int Quantity { get; set; }


    }
}
