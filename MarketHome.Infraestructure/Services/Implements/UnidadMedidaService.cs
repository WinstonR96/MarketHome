using MarketHome.Domain.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Infraestructure.Services.Implements
{
    public class UnidadMedidaService : GenericService<UnidadMedida>, IUnidadMedidaService
    {
        private readonly IUnidadMedidaRepository repository;

        public UnidadMedidaService(IUnidadMedidaRepository repository) : base(repository)
        {
            this.repository = repository;
        }
    }
}
