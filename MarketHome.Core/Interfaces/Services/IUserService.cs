using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Models;

namespace MarketHome.Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<ResponseDTO<UserDTO>> GetUserById(long Id);
        Task<ResponseDTO<long>> CreateUser(UserDTO userDTO);
        Task<ResponseDTO<long>> UpdateUser(UserDTO userDTO);
    }
}
