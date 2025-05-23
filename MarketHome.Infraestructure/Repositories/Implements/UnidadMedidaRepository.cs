using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class UnidadMedidaRepository : GenericRepository<UnidadMedida>, IUnidadMedidaRepository
    {
        private readonly BdContext dbContext;
        public UnidadMedidaRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
