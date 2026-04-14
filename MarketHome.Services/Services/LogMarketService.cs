using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Services.Services
{
    public class LogMarketService : GenericService<LogMarket>, ILogMarketService
    {
        private readonly ILogMarketRepository Repository;

        public LogMarketService(ILogMarketRepository Repository) : base(Repository)
        {
            this.Repository = Repository;
        }

        public async Task<int> deleteLogMarket(string month, string year, string quincena)
        {
            try
            {
                return await Repository.deleteLogMarket(month, year, quincena);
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
                return await Repository.GetAllLogMarketInclude();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<LogMarket> GetLogMarketyIdInclude(long id)
        {
            try
            {
                return await Repository.GetLogMarketByIdInclude(id);
            }catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> InsertList(List<LogMarket> logMarkets)
        {
            try
            {
                return await Repository.InsertList(logMarkets);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> logExists(string month, string year, string quincena)
        {
            try
            {
                return await Repository.logExists(month, year, quincena);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
