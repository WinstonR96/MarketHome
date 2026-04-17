namespace MarketHome.Contracts.DTOs.Request
{
    public class ProductDTO
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? UrlImage { get; set; }

        public string? Description { get; set; }

        public string? Category { get; set; }

        public long? IdCategory { get; set; }

        public string? UnidadMedida { get; set; }

        public long? Id_UnidadMedida { get; set; }
    }
}
