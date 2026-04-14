using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;

namespace MarketHome.Services.Services
{
    public class GenericService<TEntity> : IGenericService<TEntity> where TEntity : class
    {
        private readonly IGenericRepository<TEntity> genericRepository;

        public GenericService(IGenericRepository<TEntity> genericRepository)
        {
            this.genericRepository = genericRepository;
        }

        public async Task AddAsync(TEntity entity)
        {
            await genericRepository.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            genericRepository.Delete(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await genericRepository.GetAllAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await genericRepository.GetByIdAsync(id);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await genericRepository.SaveChangesAsync();
        }

        public void Update(TEntity entity)
        {
            genericRepository.Update(entity);
        }
    }
}
