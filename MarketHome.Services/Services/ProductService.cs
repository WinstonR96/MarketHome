using MarketHome.Core.Interfaces;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure;

namespace MarketHome.Services.Services
{
    public class ProductService : IGenericService<Product>, IProductService
    {
        //TODO: Implementar métodos de negocio relacionados con productos, utilizando el patrón Unit of Work

        //Para una implementación más sencilla, podríamos usar solo el IUnitOfWork, pero aquí se muestra cómo inyectar ambos repositorios si es necesario.
        //private readonly IUnitOfWork _unitOfWork;

        private readonly IGenericRepository<Product> _repository;
        private readonly IProductRepository _productRepository;

        //Controlador
        //public ProductService(IUnitOfWork unitOfWork)
        //{
        //    _unitOfWork = unitOfWork;
        //}

        public ProductService(IGenericRepository<Product> repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        public async Task AddAsync(Product entity)
        {
            await _productRepository.AddAsync(entity);
        }

        public void Delete(Product entity)
        {
            _productRepository.Delete(entity);
        }

        //public async Task<bool> CreateOrderAsync(Product product, int quantity)
        //{
        //    // Operación 1: Actualizar Stock
        //    product.Stock -= quantity;
        //    _unitOfWork.Products.Update(product);

        //    // Operación 2: Registrar movimiento (asumiendo otra entidad)
        //    // _unitOfWork.Orders.AddAsync(newOrder);

        //    // Se guarda TODO como una sola transacción atómica
        //    var result = await _unitOfWork.CompleteAsync();

        //    return result > 0;
        //}

        public async Task<int> deleteProductsByCategory(long IdCategory)
        {
            try
            {
                return await _productRepository.deleteProductsByCategory(IdCategory);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductByCategory(long IdCategory)
        {
            try
            {
                return await _productRepository.GetAllProductByCategory(IdCategory);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Product>> GetAllProductInclude()
        {
            try
            {
                return await _productRepository.GetAllProductInclude();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Product?> GetByIdAsync(object id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<Product> GetProductByIdInclude(long id)
        {
            try
            {
                return await _productRepository.GetProductByIdInclude(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _repository.SaveChangesAsync();
        }

        public void Update(Product entity)
        {
            _repository.Update(entity);
        }
    }
}
