using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<ResponseDTO<IEnumerable<CategoryDTO>>> GetAllCategory();
        Task<ResponseDTO<CategoryDTO>> GetCategoryById(long Id);
        Task<ResponseDTO<CategoryDTO>> UpdateCategory(CategoryDTO categoryDTO);
        Task<ResponseDTO<CategoryDTO>> DeleteCategory(CategoryDTO categoryDTO);
        Task<ResponseDTO<CategoryDTO>> CreateCategory(CategoryDTO categoryDTO);
    }
}
