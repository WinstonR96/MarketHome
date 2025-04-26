using MarketHome.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure.Repositories.Implements
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly BdContext dbContext;

        public GenericRepository(BdContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAll()
        {
            var list = await dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
            return list;
        }

        public async Task<TEntity> GetById(object id)
        {
            var entity = await dbContext.Set<TEntity>().FindAsync(id);
            if (entity != null)
                dbContext.Entry(entity).State = EntityState.Detached;
            return entity;
        }

        public async Task<long> Insert(TEntity entity)
        {
            try
            {
                dbContext.Set<TEntity>().Add(entity);
                var res = await dbContext.SaveChangesAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<TEntity> Update(TEntity entity)
        {
            dbContext.Set<TEntity>().Update(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }
    }
}
