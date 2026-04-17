using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Shared.Handlers;
using MarketHome.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TestController : ControllerBase
    {
        public TestController()
        {

        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(ResponseDTO<string>.Ok(MessageHandler.MSG_API_WORKS));
        }

        [HttpPost("Encrypt")]
        public async Task<IActionResult> Encrypt(AuthDTO entity)
        {
            string dataToJson = JsonSerializer.Serialize<AuthDTO>(entity);
            string dataEncrypt = Utils.Base64Encode(dataToJson);
            return Ok(ResponseDTO<string>.Ok(MessageHandler.MSG_OK, dataEncrypt));
        }
    }
}
