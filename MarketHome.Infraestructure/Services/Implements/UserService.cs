using MarketHome.Domain.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Infraestructure.Services.Implements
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
