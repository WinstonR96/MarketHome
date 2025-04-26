namespace MarketHome.Domain.Models;

public partial class User
{
    public long Id { get; set; }

    public long? IdAuth { get; set; }

    public string? Identification { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public bool? State { get; set; }

    public virtual Auth? IdAuthNavigation { get; set; }
}
