using MarketHome.Infraestructure.Repositories;

namespace MarketHome.Infraestructure.Services.Implements
{
    public class GenericService<TEntity> : IGenericService<TEntity> where TEntity : class
    {
        private readonly IGenericRepository<TEntity> genericRepository;

        public GenericService(IGenericRepository<TEntity> genericRepository)
        {
            this.genericRepository = genericRepository;
        }

        public async Task<IEnumerable<TEntity>> GetAll()
        {
            return await genericRepository.GetAll();
        }

        public async Task<TEntity> GetById(object id)
        {
            return await genericRepository.GetById(id);
        }

        public async Task<long> Insert(TEntity entity)
        {
            try
            {
                return await genericRepository.Insert(entity);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<TEntity> Update(TEntity entity)
        {
            return await genericRepository.Update(entity);
        }
    }
}
