using MarketHome.Application.Services;
using MarketHome.Core.DTOs;
using MarketHome.Core.Interfaces.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class LogMarketController : ControllerBase
    {
        private readonly ILogger<LogMarketController> _logger;
        private readonly ILogMarketService service;

        public LogMarketController(ILogger<LogMarketController> logger, ILogMarketService service)
        {
            _logger = logger;
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseDTO<IEnumerable<LogMarketDTO>> response = new ResponseDTO<IEnumerable<LogMarketDTO>>();
            try
            {
                var res = await service.GetAllLogMarket();
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en log Market controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            ResponseDTO<LogMarketDTO> response = new ResponseDTO<LogMarketDTO>();
            try
            {
                var res = await service.GetLogMarketById(Id);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en log Market controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] List<LogMarketDTO> entity)
        {
            ResponseDTO<List<LogMarketDTO>> response = new ResponseDTO<List<LogMarketDTO>>();
            try
            {
                var res = await service.CreateListLogMarket(entity);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en log market controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] List<LogMarketDTO> entity)
        {
            ResponseDTO<List<LogMarketDTO>> response = new ResponseDTO<List<LogMarketDTO>>();
            try
            {
                var res = await service.UpdateLogMarketByMonth(entity);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en log market controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
