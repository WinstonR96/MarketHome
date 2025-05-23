namespace MarketHome.Domain.Models;

public partial class Product
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? UrlImage { get; set; }

    public string? Description { get; set; }

    public long? IdCategory { get; set; }

    public long? Id_UnidadMedida { get; set; }

    public bool? State { get; set; }

    public virtual Category? IdCategoryNavigation { get; set; }

    public virtual UnidadMedida? IdUnidadMedidaNavigation { get; set; }

    public virtual ICollection<LogMarket> LogMarkets { get; set; } = new List<LogMarket>();
}
