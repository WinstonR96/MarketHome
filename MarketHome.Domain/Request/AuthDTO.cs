using System.ComponentModel.DataAnnotations;

namespace MarketHome.Domain.Request
{
    public class AuthDTO
    {
        public string username { get; set; }
        [Required]
        public string password { get; set; }
    }
}
