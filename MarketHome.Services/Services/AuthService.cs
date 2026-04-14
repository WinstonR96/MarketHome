using AutoMapper;
using MarketHome.Core.DTOs;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.TransversalInfraestructure;
using System.Text.Json;

namespace MarketHome.Services.Services
{
    public class AuthService: IAuthService
    {
        private readonly IGenericRepository<Auth> _repository;
        private readonly IAuthRepository _authRepository;
        private readonly IMapper mapper;

        public AuthService(IGenericRepository<Auth> repository, IAuthRepository authRepository, IMapper mapper)
        {
            _repository = repository;
            _authRepository = authRepository;
            this.mapper = mapper;
        }

        public async Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity)
        {
            ResponseDTO<string> responseDTO = new ResponseDTO<string>();
            try
            {
                var stringEntity = Utils.Base64Decode(entity.data);
                var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
                var userExists = await _authRepository.userExists(entityAuth.username);
                if (userExists)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_USERExists;
                }
                else
                {
                    entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                    Auth request = mapper.Map<Auth>(entityAuth);
                    await _repository.AddAsync(request);
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<Auth> login(string username, string password)
        {
            try
            {
                return await _authRepository.login(username, password);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity)
        {
            ResponseDTO<AuthDTO> responseDTO = new ResponseDTO<AuthDTO>();
            try
            {
                var stringEntity = Utils.Base64Decode(entity.data);
                var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
                entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                var response = await _authRepository.login(entityAuth.username, entityAuth.password);
                if (response != null)
                {
                    var responseAuthDto = mapper.Map<AuthDTO>(response);
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_LOGIN_SUCCES;
                    responseDTO.data = responseAuthDto;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_LOGIN_FAILED;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<bool> userExists(string username)
        {
            try
            {
                return await _authRepository.userExists(username);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
