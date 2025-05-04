using MarketHome.Application.Services;
using MarketHome.Domain.Request;
using MarketHome.Domain.Response;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IBusinessLogicService service;

        public AuthController(ILogger<AuthController> logger, IBusinessLogicService service)
        {
            _logger = logger;
            this.service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> register([FromBody] RequestEncrypDTO entity)
        {
            ResponseDTO<string> response = new ResponseDTO<string>();
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogError($"Error en el controller Auth: {ModelState}");
                    return BadRequest($"Error en el controller Auth: {ModelState}");
                }
                var res = await service.InsertUserAuth(entity);

                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Auth controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] RequestEncrypDTO entity)
        {
            ResponseDTO<string> response = new ResponseDTO<string>();
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogError($"Error en el controller Auth: {ModelState}");
                    return BadRequest($"Error en el controller Auth: {ModelState}");
                }
                var res = await service.Login(entity);

                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Auth controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

        }
    }
}
