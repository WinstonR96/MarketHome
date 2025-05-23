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

        public async Task<int> deleteProductsByCategory(long IdCategory)
        {
            try
            {
                List<Product> products = dbContext.Products.Where(u => u.IdCategory == IdCategory).ToList();
                products.ForEach(a => { a.State = false; });
                var res = await dbContext.SaveChangesAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Product>> GetAllProductByCategory(long IdCategory)
        {
            try
            {
                var res = await dbContext.Products.Where(s => s.IdCategory == IdCategory && s.State == true).ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Product>> GetAllProductInclude()
        {
            try
            {
                var res = dbContext.Products.Include(c => c.IdCategoryNavigation).Include(c => c.IdUnidadMedidaNavigation).ToList();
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
                var res = await dbContext.Products.Where(s => s.Id == id).Include(c => c.IdCategoryNavigation).Include(c => c.IdUnidadMedidaNavigation).FirstOrDefaultAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
    }
}
