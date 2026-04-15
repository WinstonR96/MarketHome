using MarketHome.Contracts.DTOs;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllProductInclude();
        Task<Product> GetProductByIdInclude(long id);
        Task<IEnumerable<Product>> GetAllProductByCategory(long IdCategory);
        Task<int> deleteProductsByCategory(long IdCategory);
    }
}
