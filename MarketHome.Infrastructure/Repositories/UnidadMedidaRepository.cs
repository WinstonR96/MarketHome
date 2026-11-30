using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;

namespace MarketHome.Infrastructure.Repositories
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
