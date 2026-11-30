using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Repositories
{
    public interface IAuthRepository : IGenericRepository<Auth>
    {
        Task<bool> userExists(string username);
        Task<Auth> login(string username, string password);
    }
}
