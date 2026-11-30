using AutoMapper;
using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Shared.Handlers;
using MarketHome.Shared.Helpers;
using System.Text.Json;

namespace MarketHome.Services.Services
{
    public class AuthService : IAuthService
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
            string stringEntity = Utils.Base64Decode(entity.data);
            var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
            bool userExists = await _authRepository.userExists(entityAuth.username);
            if (userExists)
            {
                return ResponseDTO<string>.Fail(message: MessageHandler.MSG_USERExists);
            }
            else
            {
                entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                Auth request = mapper.Map<Auth>(entityAuth);
                await _repository.AddAsync(request);
                await _repository.SaveChangesAsync();
                return ResponseDTO<string>.Ok(message: MessageHandler.MSG_REGISTERED_SUCCES);
            }
        }


        public async Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity)
        {
            ResponseDTO<AuthDTO> responseDTO = new ResponseDTO<AuthDTO>();
            var stringEntity = Utils.Base64Decode(entity.data);
            var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
            entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
            Auth response = await _authRepository.login(entityAuth.username, entityAuth.password);
            if (response != null)
            {
                var responseAuthDto = mapper.Map<AuthDTO>(response);                
                return ResponseDTO<AuthDTO>.Ok(message: MessageHandler.MSG_LOGIN_SUCCES, data: responseAuthDto);
            }
            else
            {
                return ResponseDTO<AuthDTO>.Fail(message: MessageHandler.MSG_LOGIN_FAILED);
            }            
        }
    }
}
