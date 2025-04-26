using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Services
{
    public interface IAuthService : IGenericService<Auth>
    {
        Task<bool> userExists(string username);
    }
}
