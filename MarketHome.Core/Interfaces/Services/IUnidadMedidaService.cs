using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IUnidadMedidaService
    {
        Task<ResponseDTO<IEnumerable<UnidadMedidaDTO>>> GetAllUnidadMedida();
    }
}
