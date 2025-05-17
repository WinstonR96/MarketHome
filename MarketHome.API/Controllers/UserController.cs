using MarketHome.Application.Services;
using MarketHome.Domain.DTOs;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IBusinessLogicService service;

        public UserController(ILogger<UserController> logger, IBusinessLogicService service)
        {
            _logger = logger;
            this.service = service;
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            ResponseDTO<UserDTO> response = new ResponseDTO<UserDTO>();
            try
            {
                var res = await service.GetUserById(Id);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en user controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
