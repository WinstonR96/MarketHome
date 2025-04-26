namespace MarketHome.Domain.Models;

public partial class Category
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool? State { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
