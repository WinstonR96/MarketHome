using MarketHome.Domain.Models;

namespace MarketHome.Domain.DTOs
{
    public class UserDTO
    {
        public long id { get; set; }

        public long? IdAuth { get; set; }

        public string? Identification { get; set; }

        public string? Name { get; set; }

        public string? LastName { get; set; }
    }
}
