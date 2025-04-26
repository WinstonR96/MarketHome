using MarketHome.Domain.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Infraestructure.Services.Implements
{
    public class AuthService: GenericService<Auth>, IAuthService
    {
        private readonly IAuthRepository Repository;

        public AuthService(IAuthRepository Repository) : base(Repository)
        {
            this.Repository = Repository;
        }

        public async Task<bool> login(string username, string password)
        {
            try
            {
                return await Repository.login(username, password);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> userExists(string username)
        {
            try
            {
                return await Repository.userExists(username);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
