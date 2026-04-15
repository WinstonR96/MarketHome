using MarketHome.Contracts.DTOs;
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
            ResponseDTO<string> response = new ResponseDTO<string>();
            try
            {
                response.error = false;
                response.message = MessageHandler.MSG_API_WORKS;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.error = true;
                response.message = MessageHandler.MSG_API_DOESNTWORKS;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost("Encrypt")]
        public async Task<IActionResult> Encrypt(AuthDTO entity)
        {
            ResponseDTO<string> response = new ResponseDTO<string>();
            try
            {
                string dataToJson = JsonSerializer.Serialize<AuthDTO>(entity);
                string dataEncrypt = Utils.Base64Encode(dataToJson);
                response.error = false;
                response.data = dataEncrypt;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.error = true;
                response.message = MessageHandler.MSG_API_DOESNTWORKS;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
