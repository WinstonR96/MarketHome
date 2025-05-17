using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> getByIdAuth(long id);
    }
}
