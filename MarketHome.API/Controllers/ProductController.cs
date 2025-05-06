using MarketHome.Application.Services;
using MarketHome.Domain.DTOs;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IBusinessLogicService service;

        public ProductController(ILogger<ProductController> logger, IBusinessLogicService service)
        {
            _logger = logger;
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseDTO<IEnumerable<ProductDTO>> response = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var res = await service.GetAllProduct();
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en product controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductDTO entity)
        {
            ResponseDTO<ProductDTO> response = new ResponseDTO<ProductDTO>();
            try
            {
                var res = await service.CreateProduct(entity);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en product controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
