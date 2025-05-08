using MarketHome.Domain.Models;

namespace MarketHome.Infraestructure.Services
{
    public interface IProductService : IGenericService<Product>
    {
        Task<IEnumerable<Product>> GetAllProductInclude();
        Task<Product> GetProductByIdInclude(long id);
    }
}
