namespace MarketHome.Domain.Models;

public partial class Auth
{
    public long Id { get; set; }

    public string Username { get; set; } = null!;

    public string Pass { get; set; } = null!;

    public bool? State { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
