using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Services.Services
{
    public class CategoryService: GenericService<Category>, ICategoryService
    {
        private readonly ICategoryRepository Repository;

        public CategoryService(ICategoryRepository Repository) : base(Repository)
        {
            this.Repository = Repository;
        }
    }
}
