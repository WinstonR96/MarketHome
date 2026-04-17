using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Shared.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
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
            var res = await _service.GetUserById(Id);
            return Ok(res);

        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserDTO entity)
        {
            var res = await _service.CreateUser(entity);
            return Ok(res);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] UserDTO entity)
        {
            var res = await _service.UpdateUser(entity);
            return Ok(res);
        }
    }
}
