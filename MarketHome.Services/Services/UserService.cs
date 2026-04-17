using AutoMapper;
using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Shared.Handlers;

namespace MarketHome.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IGenericRepository<User> _genericRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IGenericRepository<User> genericRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _genericRepository = genericRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDTO<long>> CreateUser(UserDTO userDTO)
        {
            User user = _mapper.Map<User>(userDTO);
            user.State = true;
            await _genericRepository.AddAsync(user);
            await _genericRepository.SaveChangesAsync();
            return ResponseDTO<long>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, user.Id);
        }

        public async Task<ResponseDTO<UserDTO>> GetUserById(long Id)
        {
            var user = await _userRepository.getByIdAuth(Id);
            if (user == null)
            {
                return ResponseDTO<UserDTO>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
            else
            {
                var responseUserDTO = _mapper.Map<UserDTO>(user);
                return ResponseDTO<UserDTO>.Ok(MessageHandler.MSG_OK, responseUserDTO);
            }
        }



        public async Task<ResponseDTO<long>> UpdateUser(UserDTO userDTO)
        {
            var user = _mapper.Map<User>(userDTO);
            user.State = true;
            _genericRepository.Update(user);
            await _genericRepository.SaveChangesAsync();
            return ResponseDTO<long>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, user.Id);            
        }
    }
}
