using AutoMapper;
using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infrastructure;
using MarketHome.Shared.Handlers;

namespace MarketHome.Services.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _repository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;



        public ProductService(IGenericRepository<Product> repository, IProductRepository productRepository, IMapper mapper)
        {
            _repository = repository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDTO<ProductDTO>> CreateProduct(ProductDTO productDTO)
        {
            Product product = _mapper.Map<Product>(productDTO);
            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
            return ResponseDTO<ProductDTO>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, productDTO);           

        }

        public async Task<ResponseDTO<ProductDTO>> DeleteProduct(ProductDTO productDTO)
        {
            var product = _mapper.Map<Product>(productDTO);
            product.State = false;
            _repository.Update(product);
            await _repository.SaveChangesAsync();
            return ResponseDTO<ProductDTO>.Ok(MessageHandler.MSG_DELETE_SUCCES, productDTO);
        }

        public async Task<ResponseDTO<long>> deleteProductsByCategory(long IdCategory)
        {
            var res = await _productRepository.deleteProductsByCategory(IdCategory);
            return ResponseDTO<long>.Ok(MessageHandler.MSG_DELETE_SUCCES, res);            
        }

        public async Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProduct()
        {
            var resList = await _productRepository.GetAllProductInclude();
            if (resList.Any())
            {
                resList = resList.Where(s => s.State == true).ToList();
                var resListDTO = _mapper.Map<IEnumerable<ProductDTO>>(resList);
                return ResponseDTO<IEnumerable<ProductDTO>>.Ok(MessageHandler.MSG_OK, resListDTO);
            }
            else
            {
                return ResponseDTO<IEnumerable<ProductDTO>>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
        }

        public async Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProductByCategory(long idCategory)
        {
            var resList = await _productRepository.GetAllProductByCategory(idCategory);
            var resListDTO = _mapper.Map<IEnumerable<ProductDTO>>(resList);
            if (resList.Any())
            {
                return ResponseDTO<IEnumerable<ProductDTO>>.Ok(MessageHandler.MSG_OK, resListDTO);
            }
            else
            {
                return ResponseDTO<IEnumerable<ProductDTO>>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
        }

        public async Task<ResponseDTO<ProductDTO>> GetProductById(long Id)
        {
            var productRes = await _productRepository.GetProductByIdInclude(Id);
            if (productRes == null || productRes.State == false)
            {
                return ResponseDTO<ProductDTO>.Ok(MessageHandler.MSG_DATA_NOT_FOUND);
            }
            else
            {
                var productDTO = _mapper.Map<ProductDTO>(productRes);
                return ResponseDTO<ProductDTO>.Ok(MessageHandler.MSG_OK, productDTO);
            }
        }

        public async Task<ResponseDTO<ProductDTO>> UpdateProduct(ProductDTO productDTO)
        {
            var product = _mapper.Map<Product>(productDTO);
            product.State = true;
            _repository.Update(product);
            await _repository.SaveChangesAsync();
            return ResponseDTO<ProductDTO>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, productDTO);
            
        }

    }
}
