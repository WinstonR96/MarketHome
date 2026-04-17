using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;

namespace MarketHome.Infrastructure.Repositories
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
            var userAuth = dbContext.Auths.Where(b => b.Username == username && b.Pass == password).FirstOrDefault();
            return userAuth;
        }

        public async Task<bool> userExists(string username)
        {
            bool res = false;
            var userAuth = dbContext.Auths.Where(b => b.Username == username).FirstOrDefault();
            if (userAuth != null)
            {
                res = true;
            }

            return res;
        }
    }
}
