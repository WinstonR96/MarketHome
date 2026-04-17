using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IProductService
    {
        Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProduct();
        Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProductByCategory(long idCategory);
        Task<ResponseDTO<ProductDTO>> CreateProduct(ProductDTO productDTO);
        Task<ResponseDTO<ProductDTO>> GetProductById(long Id);
        Task<ResponseDTO<ProductDTO>> UpdateProduct(ProductDTO productDTO);
        Task<ResponseDTO<ProductDTO>> DeleteProduct(ProductDTO productDTO);
        Task<ResponseDTO<long>> deleteProductsByCategory(long IdCategory);
    }
}
