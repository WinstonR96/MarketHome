using MarketHome.Contracts.DTOs;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity);
        Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity);
    }
}
