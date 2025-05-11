using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories
{
    public interface ILogMarketRepository : IGenericRepository<LogMarket>
    {
        Task<int> InsertList(List<LogMarket> logMarkets);
        Task<IEnumerable<LogMarket>> GetAllLogMarketInclude();
        Task<LogMarket> GetLogMarketByIdInclude(long id);
        Task<bool> logExists(string month, string year);
        Task<int> deleteLogMarket(string month, string year);
    }
}
