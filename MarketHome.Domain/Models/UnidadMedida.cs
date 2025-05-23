namespace MarketHome.Domain.Models
{
    public partial class UnidadMedida
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public bool? State { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
