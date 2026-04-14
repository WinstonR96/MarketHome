using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface ILogMarketService
    {
        Task<int> InsertList(List<LogMarket> logMarkets);
        Task<IEnumerable<LogMarket>> GetAllLogMarketInclude();
        Task<LogMarket> GetLogMarketyIdInclude(long id);
        Task<bool> logExists(string month, string year, string quincena);
        Task<int> deleteLogMarket(string month, string year, string quincena);
    }
}
