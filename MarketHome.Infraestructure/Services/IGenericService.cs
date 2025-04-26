namespace MarketHome.Infraestructure.Services
{
    public interface IGenericService<TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetAll();
        Task<TEntity> GetById(object id);
        Task<long> Insert(TEntity entity);
        Task<TEntity> Update(TEntity entity);

    }
}
