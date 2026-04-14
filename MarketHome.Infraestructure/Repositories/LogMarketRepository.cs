using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure.Repositories
{
    public class LogMarketRepository : GenericRepository<LogMarket>, ILogMarketRepository
    {
        private readonly BdContext dbContext;
        public LogMarketRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> deleteLogMarket(string month, string year, string quincena)
        {
            try
            {
                var res = await dbContext.LogMarkets.Where(s => s.Month == month && s.Year == year && s.Quincena == quincena).ToListAsync();
                dbContext.LogMarkets.RemoveRange(res);
                return dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<LogMarket>> GetAllLogMarketInclude()
        {
            try
            {
                var res = dbContext.LogMarkets
                    .Include(c => c.IdProductNavigation)
                    .ThenInclude(x => x.IdCategoryNavigation)
                    .Include(c => c.IdProductNavigation)
                    .ThenInclude(x => x.IdUnidadMedidaNavigation)
                    .ToList();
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

        public async Task<bool> logExists(string month, string year, string quincena)
        {
            bool res = false;
            try
            {
                var log = dbContext.LogMarkets.Where(b => b.Month == month && b.Year == year && b.Quincena == quincena).FirstOrDefault();
                if (log != null)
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
