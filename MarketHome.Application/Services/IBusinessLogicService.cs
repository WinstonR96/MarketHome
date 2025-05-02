using MarketHome.Domain.Request;
using MarketHome.Domain.Response;

namespace MarketHome.Application.Services
{
    public interface IBusinessLogicService
    {
        Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity);
        Task<ResponseDTO<string>> Login(RequestEncrypDTO entity);
        Task<ResponseDTO<IEnumerable<CategoryDTO>>> GetAllCategory();
    }
}
