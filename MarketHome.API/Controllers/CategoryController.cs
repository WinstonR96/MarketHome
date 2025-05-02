using MarketHome.Application.Services;
using MarketHome.Domain.Request;
using MarketHome.Domain.Response;
using MarketHome.TransversalInfraestructure;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly IBusinessLogicService service;

        public CategoryController(ILogger<CategoryController> logger, IBusinessLogicService service)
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
                response.message = ErrorHandler.MSG_ERROR_DESCRIPTION;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
