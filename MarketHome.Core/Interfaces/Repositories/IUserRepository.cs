using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> getByIdAuth(long id);
    }
}
