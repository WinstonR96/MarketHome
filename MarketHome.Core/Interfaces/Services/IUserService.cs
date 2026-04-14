using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<User> getByIdAuth(long id);
    }
}
