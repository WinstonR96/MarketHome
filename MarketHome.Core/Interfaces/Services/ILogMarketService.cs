using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface ILogMarketService
    {
        Task<ResponseDTO<IEnumerable<LogMarketDTO>>> GetAllLogMarket();
        Task<ResponseDTO<List<LogMarketDTO>>> CreateListLogMarket(List<LogMarketDTO> logMarketDTOs);
        Task<ResponseDTO<LogMarketDTO>> GetLogMarketById(long Id);
        Task<ResponseDTO<List<LogMarketDTO>>> UpdateLogMarketByMonth(List<LogMarketDTO> logMarketDTOs);

    }
}
