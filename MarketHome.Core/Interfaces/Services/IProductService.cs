using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IProductService : IGenericService<Product>
    {
        Task<IEnumerable<Product>> GetAllProductInclude();
        Task<Product> GetProductByIdInclude(long id);
        Task<IEnumerable<Product>> GetAllProductByCategory(long IdCategory);
        Task<int> deleteProductsByCategory(long IdCategory);
    }
}
