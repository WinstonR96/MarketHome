using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly BdContext dbContext;

        public ProductRepository(BdContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task AddAsync(Product product) =>
            await dbContext.Products.AddAsync(product);


        public void Delete(Product product) => dbContext.Products.Remove(product);

        public async Task<bool> SaveChangesAsync()
        {
            return await dbContext.SaveChangesAsync() > 0;
        }

        public void Update(Product product) => dbContext.Products.Update(product);

        public async Task<IEnumerable<Product>> GetAllAsync() =>
            await dbContext.Products.ToListAsync();

        public async Task<Product?> GetByIdAsync(object id) =>
           await dbContext.Products.FindAsync(id);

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
