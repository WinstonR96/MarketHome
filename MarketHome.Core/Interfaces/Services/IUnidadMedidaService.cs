using MarketHome.Contracts.DTOs;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IUnidadMedidaService
    {
        Task<ResponseDTO<IEnumerable<UnidadMedidaDTO>>> GetAllUnidadMedida();
    }
}
