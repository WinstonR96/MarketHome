using MarketHome.Domain.Request;
using MarketHome.Domain.Response;

namespace MarketHome.Application.Services
{
    public interface IBusinessLogicService
    {
        Task<ResponseDTO> InsertUserAuth(AuthDTO entity);
        Task<ResponseDTO> Login(AuthDTO entity);
    }
}
