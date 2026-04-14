using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;

namespace MarketHome.Services.Services
{
    public class UnidadMedidaService : IUnidadMedidaService
    {
        private readonly IGenericRepository<UnidadMedida> _repository;
        private readonly IUnidadMedidaRepository _unidadRepository;

        public UnidadMedidaService(IGenericRepository<UnidadMedida> repository, IUnidadMedidaRepository unidadRepository)
        {
            _repository = repository;
            _unidadRepository = unidadRepository;
        }
    }
}
