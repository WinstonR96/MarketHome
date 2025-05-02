using AutoMapper;
using MarketHome.Domain.Models;
using MarketHome.Domain.Request;
using MarketHome.Domain.Response;
using MarketHome.Infraestructure.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MarketHome.Application.Services.Implements
{
    public class BusinessLogicService : IBusinessLogicService
    {
        private readonly ILogger<BusinessLogicService> logger;
        private readonly IMapper mapper;
        private readonly IAuthService authService;

        public BusinessLogicService(ILogger<BusinessLogicService> logger, IMapper mapper, IAuthService authService)
        {
            this.logger = logger;
            this.mapper = mapper;
            this.authService = authService;
        }

        public async Task<ResponseDTO> InsertUserAuth(RequestEncrypDTO entity)
        {
            ResponseDTO responseDTO = new ResponseDTO();
            try
            {
                var stringEntity = Utils.Base64Decode(entity.data); 
                var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
                var userExists = await authService.userExists(entityAuth.username);
                if (userExists)
                {
                    responseDTO.error = false;
                    responseDTO.message = ErrorHandler.MSG_USERExists;
                }
                else
                {
                    entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                    var request = mapper.Map<Auth>(entityAuth);
                    var response = await authService.Insert(request);
                    if (response > 0)
                    {
                        responseDTO.error = false;
                        responseDTO.message = ErrorHandler.MSG_REGISTERED_SUCCES;
                    }
                    else
                    {
                        responseDTO.error = true;
                        responseDTO.message = ErrorHandler.MSG_REGISTERED_FAILED;
                    }
                }                           
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return responseDTO;            

        }

        public async Task<ResponseDTO> Login(RequestEncrypDTO entity)
        {
            ResponseDTO responseDTO = new ResponseDTO();
            try
            {
                var stringEntity = Utils.Base64Decode(entity.data);
                var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
                entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                var response = await authService.login(entityAuth.username, entityAuth.password);
                if (response)
                {
                    responseDTO.error = false;
                    responseDTO.message = ErrorHandler.MSG_LOGIN_SUCCES;
                    responseDTO.Data = entityAuth.username;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = ErrorHandler.MSG_LOGIN_FAILED;
                    
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }
    }
}
