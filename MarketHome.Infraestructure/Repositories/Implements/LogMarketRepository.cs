using MarketHome.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class LogMarketRepository : GenericRepository<LogMarket>, ILogMarketRepository
    {
        private readonly BdContext dbContext;
        public LogMarketRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<LogMarket>> GetAllLogMarketInclude()
        {
            try
            {
                var res = dbContext.LogMarkets.Include(c => c.IdProductNavigation).ThenInclude(x => x.IdCategoryNavigation).ToList();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<LogMarket> GetLogMarketByIdInclude(long id)
        {
            try
            {
                var res = await dbContext.LogMarkets.Where(s => s.Id == id).Include(c => c.IdProductNavigation).ThenInclude(x => x.IdCategoryNavigation).FirstOrDefaultAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> InsertList(List<LogMarket> logMarkets)
        {
            try
            {
                dbContext.Set<LogMarket>().AddRange(logMarkets);
                return await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
