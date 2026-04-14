using MarketHome.Application.Services;
using MarketHome.Core.DTOs;
using MarketHome.Core.Interfaces.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _service;

        public UserController(ILogger<UserController> logger, IUserService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            ResponseDTO<UserDTO> response = new ResponseDTO<UserDTO>();
            try
            {
                var res = await _service.GetUserById(Id);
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

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserDTO entity)
        {
            ResponseDTO<long> response = new ResponseDTO<long>();
            try
            {
                var res = await _service.CreateUser(entity);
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

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] UserDTO entity)
        {
            ResponseDTO<long> response = new ResponseDTO<long>();
            try
            {
                var res = await _service.UpdateUser(entity);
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
