using MarketHome.Domain.Models;
using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Infraestructure.Services.Implements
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
