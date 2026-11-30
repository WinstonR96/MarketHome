using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infrastructure.Repositories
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
            List<Product> products = dbContext.Products.Where(u => u.IdCategory == IdCategory).AsNoTracking().ToList();
            //products.ForEach(a => { a.State = false; });
            dbContext.Products.RemoveRange(products);
            var res = await dbContext.SaveChangesAsync();
            return res;

        }

        public async Task<IEnumerable<Product>> GetAllProductByCategory(long IdCategory)
        {

            var res = await dbContext.Products.Where(s => s.IdCategory == IdCategory && s.State == true).ToListAsync();
            return res;
        }

        public async Task<IEnumerable<Product>> GetAllProductInclude()
        {
            var res = dbContext.Products.Include(c => c.IdCategoryNavigation).Include(c => c.IdUnidadMedidaNavigation).ToList();
            return res;

        }


        public async Task<Product> GetProductByIdInclude(long id)
        {
            var res = await dbContext.Products.Where(s => s.Id == id).Include(c => c.IdCategoryNavigation).Include(c => c.IdUnidadMedidaNavigation).FirstOrDefaultAsync();
            return res;

        }

    }
}
