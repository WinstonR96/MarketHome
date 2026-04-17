using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Repositories
{
    public interface ILogMarketRepository : IGenericRepository<LogMarket>
    {
        Task<int> InsertList(List<LogMarket> logMarkets);
        Task<IEnumerable<LogMarket>> GetAllLogMarketInclude();
        Task<LogMarket> GetLogMarketByIdInclude(long id);
        Task<bool> logExists(string month, string year, string quincena);
        Task<int> deleteLogMarket(string month, string year, string quincena);
    }
}
