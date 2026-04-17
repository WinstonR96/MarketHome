using MarketHome.Core.Exceptions;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly BdContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(BdContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(object id) => await _dbSet.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Delete(T entity) => _dbSet.Remove(entity);

        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                 return await _context.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException ex)
            {
                throw new PersistenceException($"Error al guardar en la base de datos: {ex}");
            }
        }
    }
}

