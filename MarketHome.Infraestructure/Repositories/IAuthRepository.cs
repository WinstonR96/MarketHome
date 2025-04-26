using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories
{
    public interface IAuthRepository : IGenericRepository<Auth>
    {
        Task<bool> userExists(string username);
    }
}
