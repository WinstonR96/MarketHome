using MarketHome.Domain.DTOs;
using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllProductInclude();
        Task<Product> GetProductByIdInclude(long id);
        Task<IEnumerable<Product>> GetAllProductByCategory(long IdCategory);
        Task<int> deleteProductsByCategory(long IdCategory);
    }
}
