using AutoMapper;
using MarketHome.Domain.Models;
using MarketHome.Domain.Request;
using MarketHome.Domain.Response;
using MarketHome.Infraestructure.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.Extensions.Logging;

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

        public async Task<ResponseDTO> InsertUserAuth(AuthDTO entity)
        {
            ResponseDTO responseDTO = new ResponseDTO();
            try
            {
                var userExists = await authService.userExists(entity.username);
                if (userExists)
                {
                    responseDTO.error = false;
                    responseDTO.message = ErrorHandler.MSG_USERExists;
                }
                else
                {
                    entity.password = Utils.ComputeSha256Hash(entity.password);
                    var request = mapper.Map<Auth>(entity);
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

        public async Task<ResponseDTO> Login(AuthDTO entity)
        {
            ResponseDTO responseDTO = new ResponseDTO();
            try
            {
                entity.password = Utils.ComputeSha256Hash(entity.password);
                var response = await authService.login(entity.username, entity.password);
                if (response)
                {
                    responseDTO.error = false;
                    responseDTO.message = ErrorHandler.MSG_LOGIN_SUCCES;
                    responseDTO.Data = entity;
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
