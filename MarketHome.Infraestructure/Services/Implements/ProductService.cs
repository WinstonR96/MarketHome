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
    }
}
