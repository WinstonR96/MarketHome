using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity);
        Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity);
    }
}
