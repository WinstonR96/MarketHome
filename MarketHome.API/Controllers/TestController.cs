using MarketHome.Application.Services;
using MarketHome.Domain.Request;
using MarketHome.Domain.Response;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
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
                response.Data = dataEncrypt;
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
