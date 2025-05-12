namespace MarketHome.Domain.Models;

public partial class LogMarket
{
    public long Id { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public string Quincena { get; set; } = null!;

    public long IdProduct { get; set; }

    public int Quantity { get; set; }

    public string Description { get; set; } = null!;

    public bool? State { get; set; }

    public virtual Product IdProductNavigation { get; set; } = null!;
}
