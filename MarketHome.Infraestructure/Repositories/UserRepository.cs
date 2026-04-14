using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly BdContext dbContext;


        public UserRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<User> getByIdAuth(long id)
        {
            try
            {
                var user = await dbContext.Users.Where(s => s.IdAuth == id).FirstOrDefaultAsync();
                return user;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
