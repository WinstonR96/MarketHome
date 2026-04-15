using MarketHome.Contracts.DTOs;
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
