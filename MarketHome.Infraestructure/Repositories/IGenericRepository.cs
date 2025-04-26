namespace MarketHome.Infraestructure.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetAll();
        Task<TEntity> GetById(object id);
        Task<long> Insert(TEntity entity);
        Task<TEntity> Update(TEntity entity);
    }
}
