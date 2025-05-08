using MarketHome.Domain.DTOs;
using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllProductInclude();
        Task<Product> GetProductByIdInclude(long id);
    }
}
