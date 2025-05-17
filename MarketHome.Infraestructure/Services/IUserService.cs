using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Services
{
    public interface IUserService : IGenericService<User>
    {
        Task<User> getByIdAuth(long id);
    }
}
