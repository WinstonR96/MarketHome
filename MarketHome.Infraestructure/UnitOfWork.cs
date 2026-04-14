using MarketHome.Core.Interfaces;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;
using MarketHome.Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarketHome.Infraestructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BdContext _context;

        // Repositorios (Lazy loading opcional)
        public IGenericRepository<Product> Products { get; private set; }
        public IGenericRepository<Category> Categories { get; private set; }
        public IGenericRepository<Auth> Auths { get; private set; }
        public IGenericRepository<LogMarket> LogsMarket { get; private set; }
        public IGenericRepository<UnidadMedida> unidadesMedida { get; private set; }
        public IGenericRepository<User> users { get; private set; }

        public UnitOfWork(BdContext context)
        {
            _context = context;
            // Compartimos el MISMO contexto entre repositorios
            Products = new GenericRepository<Product>(_context);
            Categories = new GenericRepository<Category>(_context);
            Auths = new GenericRepository<Auth>(_context);
            LogsMarket = new GenericRepository<LogMarket>(_context);
            unidadesMedida = new GenericRepository<UnidadMedida>(_context);
            users = new GenericRepository<User>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
