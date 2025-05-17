using MarketHome.Domain.DTOs;
using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories
{
    public interface IAuthRepository : IGenericRepository<Auth>
    {
        Task<bool> userExists(string username);
        Task<Auth> login(string username, string password);
    }
}
