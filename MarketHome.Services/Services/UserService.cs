using AutoMapper;
using MarketHome.Contracts.DTOs;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.TransversalInfraestructure;

namespace MarketHome.Services.Services
{
    public class UserService :  IUserService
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
            ResponseDTO<long> responseDTO = new ResponseDTO<long>();
            try
            {
                User user = _mapper.Map<User>(userDTO);
                user.State = true;
                await _genericRepository.AddAsync(user);
                bool isSaved = await _genericRepository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }


                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<UserDTO>> GetUserById(long Id)
        {
            ResponseDTO<UserDTO> responseDTO = new ResponseDTO<UserDTO>();
            try
            {
                var user = await _userRepository.getByIdAuth(Id);
                if (user == null)
                {
                    responseDTO.error = false;
                    responseDTO.data = null;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var responseUserDTO = _mapper.Map<UserDTO>(user);
                    responseDTO.error = false;
                    responseDTO.data = responseUserDTO;
                    responseDTO.message = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }



        public async Task<ResponseDTO<long>> UpdateUser(UserDTO userDTO)
        {
            ResponseDTO<long> responseDTO = new ResponseDTO<long>();
            try
            {
                var user = _mapper.Map<User>(userDTO);
                user.State = true;
                _genericRepository.Update(user);
                bool isSaved = await _genericRepository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;

                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }


                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
