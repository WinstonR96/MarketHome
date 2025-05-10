using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Services
{
    public interface ILogMarketService : IGenericService<LogMarket>
    {
        Task<int> InsertList(List<LogMarket> logMarkets);
        Task<IEnumerable<LogMarket>> GetAllLogMarketInclude();
        Task<LogMarket> GetLogMarketyIdInclude(long id);
    }
}
