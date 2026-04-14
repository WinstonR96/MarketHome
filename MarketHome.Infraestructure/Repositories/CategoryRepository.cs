using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;

namespace MarketHome.Infraestructure.Repositories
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
