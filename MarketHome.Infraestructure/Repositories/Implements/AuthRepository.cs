using MarketHome.Domain.DTOs;
using MarketHome.Domain.Models;
using Microsoft.Identity.Client;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class AuthRepository : GenericRepository<Auth>, IAuthRepository
    {
        private readonly BdContext dbContext;
        public AuthRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Auth> login(string username, string password)
        {
            try
            {
                var userAuth = dbContext.Auths.Where(b => b.Username == username && b.Pass == password).FirstOrDefault();
                return userAuth;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> userExists(string username)
        {
            bool res = false;
            try
            {
                var userAuth = dbContext.Auths.Where(b => b.Username == username).FirstOrDefault();
                if (userAuth != null)
                {
                    res = true;
                }

                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
