using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Auth> Auths { get; }
        IGenericRepository<LogMarket> LogsMarket { get; }
        IGenericRepository<UnidadMedida> unidadesMedida { get; }
        IGenericRepository<User> users { get; }

        // El método que hace el SaveChanges() centralizado
        Task<int> CompleteAsync();
    }
}
