using MarketHome.Application.Services;
using MarketHome.Core.DTOs;
using MarketHome.Core.Interfaces.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly ICategoryService service;

        public CategoryController(ILogger<CategoryController> logger, ICategoryService service)
        {
            _logger = logger;
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseDTO<IEnumerable<CategoryDTO>> response = new ResponseDTO<IEnumerable<CategoryDTO>>();
            try
            {
                var res = await service.GetAllCategory();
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

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            ResponseDTO<CategoryDTO> response = new ResponseDTO<CategoryDTO>();
            try
            {
                var res = await service.GetCategoryById(Id);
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
        public async Task<IActionResult> Update([FromBody] CategoryDTO entity)
        {
            ResponseDTO<CategoryDTO> response = new ResponseDTO<CategoryDTO>();
            try
            {
                var res = await service.UpdateCategory(entity);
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
        public async Task<IActionResult> Post([FromBody] CategoryDTO entity)
        {
            ResponseDTO<CategoryDTO> response = new ResponseDTO<CategoryDTO>();
            try
            {
                var res = await service.CreateCategory(entity);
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
        public async Task<IActionResult> Delete([FromBody] CategoryDTO entity)
        {
            ResponseDTO<CategoryDTO> response = new ResponseDTO<CategoryDTO>();
            try
            {
                var res = await service.DeleteCategory(entity);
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
    }
}
