using AutoMapper;
using MarketHome.Contracts.DTOs;
using MarketHome.Core.Interfaces;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure;
using MarketHome.TransversalInfraestructure;

namespace MarketHome.Services.Services
{
    public class ProductService : IProductService
    {
        //TODO: Implementar métodos de negocio relacionados con productos, utilizando el patrón Unit of Work

        //Para una implementación más sencilla, podríamos usar solo el IUnitOfWork, pero aquí se muestra cómo inyectar ambos repositorios si es necesario.
        //private readonly IUnitOfWork _unitOfWork;

        private readonly IGenericRepository<Product> _repository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        //Controlador
        //public ProductService(IUnitOfWork unitOfWork)
        //{
        //    _unitOfWork = unitOfWork;
        //}

        public ProductService(IGenericRepository<Product> repository, IProductRepository productRepository, IMapper mapper)
        {
            _repository = repository;
            _productRepository = productRepository;
            _mapper = mapper;  
        }

        public async Task<ResponseDTO<ProductDTO>> CreateProduct(ProductDTO productDTO)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                Product product = _mapper.Map<Product>(productDTO);
                await _repository.AddAsync(product);
                bool isSaved = await _repository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = productDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }


                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<ProductDTO>> DeleteProduct(ProductDTO productDTO)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var product = _mapper.Map<Product>(productDTO);
                product.State = false;
                _repository.Update(product);
                bool isSaved = await _repository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DELETE_SUCCES;
                    responseDTO.data = productDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DELETE_FAILED;
                }


                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<long>> deleteProductsByCategory(long IdCategory)
        {
            ResponseDTO<long> responseDTO = new ResponseDTO<long>();
            try
            {
                var res = await _productRepository.deleteProductsByCategory(IdCategory);
                if (res > 0)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DELETE_SUCCES;
                    responseDTO.data = res;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DELETE_FAILED;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProduct()
        {
            ResponseDTO<IEnumerable<ProductDTO>> responseDTO = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var resList = await _productRepository.GetAllProductInclude();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = _mapper.Map<IEnumerable<ProductDTO>>(resList);
                    responseDTO.error = false;
                    responseDTO.data = resListDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProductByCategory(long idCategory)
        {
            ResponseDTO<IEnumerable<ProductDTO>> responseDTO = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var resList = await _productRepository.GetAllProductByCategory(idCategory);
                var resListDTO = _mapper.Map<IEnumerable<ProductDTO>>(resList);
                if (resList.Any())
                {
                    responseDTO.error = false;
                    responseDTO.data = resListDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                    responseDTO.data = resListDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<ResponseDTO<ProductDTO>> GetProductById(long Id)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var productRes = await _productRepository.GetProductByIdInclude(Id);
                if (productRes == null || productRes.State == false)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var productDTO = _mapper.Map<ProductDTO>(productRes);
                    responseDTO.error = false;
                    responseDTO.data = productDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<ProductDTO>> UpdateProduct(ProductDTO productDTO)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var product = _mapper.Map<Product>(productDTO);
                product.State = true;
                _repository.Update(product);
                bool isSaved = await _repository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = productDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }


                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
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


    }
}
