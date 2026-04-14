using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;

namespace MarketHome.Services.Services
{
    public class UserService : GenericService<User>, IUserService
    {
        private readonly IUserRepository Repository;

        public UserService(IUserRepository repository) : base(repository)
        {
            Repository = repository;
        }

        public async Task<User> getByIdAuth(long id)
        {
            try
            {
                return await Repository.getByIdAuth(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
