using MarketHome.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly BdContext dbContext;
        public ProductRepository(BdContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Product>> GetAllProductInclude()
        {
            try
            {
                var res = dbContext.Products.Include(c => c.IdCategoryNavigation).ToList();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Product> GetProductByIdInclude(long id)
        {
            try
            {
                var res = await dbContext.Products.Where(s => s.Id == id).Include(c => c.IdCategoryNavigation).FirstOrDefaultAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
