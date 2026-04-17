using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Shared.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IAuthService service;

        public AuthController(ILogger<AuthController> logger, IAuthService service)
        {
            _logger = logger;
            this.service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> register([FromBody] RequestEncrypDTO entity)
        {
            ResponseDTO<string> response = new ResponseDTO<string>();
            if (!ModelState.IsValid)
            {
                _logger.LogError($"Error en el controller Auth: {ModelState}");
                return BadRequest($"Error en el controller Auth: {ModelState}");
            }
            var res = await service.InsertUserAuth(entity);

            return Ok(res);


        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] RequestEncrypDTO entity)
        {
            ResponseDTO<AuthDTO> response = new ResponseDTO<AuthDTO>();

            if (!ModelState.IsValid)
            {
                _logger.LogError($"Error en el controller Auth: {ModelState}");
                return BadRequest($"Error en el controller Auth: {ModelState}");
            }
            var res = await service.Login(entity);

            return Ok(res);


        }
    }
}
