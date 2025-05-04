using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly BdContext dbContext;
        public ProductRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
