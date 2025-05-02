using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private readonly BdContext dbContext;
        public CategoryRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
