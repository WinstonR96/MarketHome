using MarketHome.Application.Services;
using MarketHome.Core.DTOs;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IProductService _service;

        public ProductController(ILogger<ProductController> logger, IProductService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseDTO<IEnumerable<ProductDTO>> response = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var res = await _service.GetAllProduct();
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

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            ResponseDTO<ProductDTO> response = new ResponseDTO<ProductDTO>();
            try
            {
                var res = await _service.GetProductById(Id);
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

        [HttpGet]
        [Route("[action]/{IdCategory}")]
        public async Task<IActionResult> GetByCategory(long IdCategory)
        {
            ResponseDTO<IEnumerable<ProductDTO>> response = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var res = await _service.GetAllProductByCategory(IdCategory);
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
                var res = await _service.CreateProduct(entity);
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
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] ProductDTO entity)
        {
            ResponseDTO<ProductDTO> response = new ResponseDTO<ProductDTO>();
            try
            {
                var res = await _service.UpdateProduct(entity);
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en category controller: {ex.Message}");
                response.error = true;
                response.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Deletebycategory([FromBody] CategoryDTO entity)
        {
            ResponseDTO<long> response = new ResponseDTO<long>();
            try
            {
                var res = await _service.deleteProductsByCategory(entity.Id);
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
        [Route("[action]")]
        public async Task<IActionResult> Delete([FromBody] ProductDTO entity)
        {
            ResponseDTO<ProductDTO> response = new ResponseDTO<ProductDTO>();
            try
            {
                var res = await _service.DeleteProduct(entity);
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
