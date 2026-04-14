using MarketHome.Application.Services;
using MarketHome.Core.DTOs;
using MarketHome.Core.Interfaces.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class UnitController : ControllerBase
    {
        private readonly ILogger<UnitController> _logger;
        private readonly IUnidadMedidaService service;


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseDTO<IEnumerable<UnidadMedidaDTO>> response = new ResponseDTO<IEnumerable<UnidadMedidaDTO>>();
            try
            {
                var res = await service.
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Unit controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
