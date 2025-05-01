using MarketHome.Domain.Request;
using MarketHome.Domain.Response;

namespace MarketHome.Application.Services
{
    public interface IBusinessLogicService
    {
        Task<ResponseDTO> InsertUserAuth(RequestEncrypDTO entity);
        Task<ResponseDTO> Login(RequestEncrypDTO entity);
    }
}
