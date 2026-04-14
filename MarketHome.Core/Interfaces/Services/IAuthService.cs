using MarketHome.Core.DTOs;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IAuthService
    {
        //Task<bool> userExists(string username);
        //Task<Auth> login(string username, string password);
        Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity);
        Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity);
    }
}
