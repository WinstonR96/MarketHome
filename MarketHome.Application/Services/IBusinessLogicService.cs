using MarketHome.Domain.DTOs;

namespace MarketHome.Application.Services
{
    public interface IBusinessLogicService
    {
        Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity);
        Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity);
        Task<ResponseDTO<IEnumerable<CategoryDTO>>> GetAllCategory();
        Task<ResponseDTO<CategoryDTO>> GetCategoryById(long Id);
        Task<ResponseDTO<CategoryDTO>> UpdateCategory(CategoryDTO categoryDTO);
        Task<ResponseDTO<CategoryDTO>> DeleteCategory(CategoryDTO categoryDTO);
        Task<ResponseDTO<CategoryDTO>> CreateCategory(CategoryDTO categoryDTO);
        Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProduct();
        Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProductByCategory(long idCategory);
        Task<ResponseDTO<ProductDTO>> CreateProduct(ProductDTO productDTO);
        Task<ResponseDTO<ProductDTO>> GetProductById(long Id);
        Task<ResponseDTO<ProductDTO>> UpdateProduct(ProductDTO productDTO);
        Task<ResponseDTO<ProductDTO>> DeleteProduct(ProductDTO categoryDTO);
        Task<ResponseDTO<IEnumerable<LogMarketDTO>>> GetAllLogMarket();
        Task<ResponseDTO<List<LogMarketDTO>>> CreateListLogMarket(List<LogMarketDTO> logMarketDTOs);
        Task<ResponseDTO<LogMarketDTO>> GetLogMarketById(long Id);
        Task<ResponseDTO<List<LogMarketDTO>>> UpdateLogMarketByMonth(List<LogMarketDTO> logMarketDTOs);
        Task<ResponseDTO<UserDTO>> GetUserById(long Id);
        Task<ResponseDTO<long>> CreateUser(UserDTO userDTO);
        Task<ResponseDTO<long>> UpdateUser(UserDTO userDTO);
        Task<ResponseDTO<long>> deleteProductsByCategory(long IdCategory);
        Task<ResponseDTO<IEnumerable<UnidadMedidaDTO>>> GetAllUnidadMedida();
    }
}
