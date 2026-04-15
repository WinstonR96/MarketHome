using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;

namespace MarketHome.Infrastructure.Repositories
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
