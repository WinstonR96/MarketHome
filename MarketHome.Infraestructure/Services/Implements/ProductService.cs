using MarketHome.Domain.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Infraestructure.Services.Implements
{
    public class ProductService : GenericService<Product>, IProductService
    {
        private readonly IProductRepository Repository;

        public ProductService(IProductRepository Repository) : base(Repository)
        {
            this.Repository = Repository;
        }

        public async Task<IEnumerable<Product>> GetAllProductInclude()
        {
            try
            {
                return await Repository.GetAllProductInclude();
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
                return await Repository.GetProductByIdInclude(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
