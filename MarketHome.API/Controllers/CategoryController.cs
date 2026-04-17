using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Shared.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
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
            var res = await service.GetAllCategory();
            return Ok(res);

        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            var res = await service.GetCategoryById(Id);
            return Ok(res);

        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] CategoryDTO entity)
        {
            var res = await service.UpdateCategory(entity);
            return Ok(res);

        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CategoryDTO entity)
        {
            var res = await service.CreateCategory(entity);
            return Ok(res);
        }
        

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Delete([FromBody] CategoryDTO entity)
        {
            var res = await service.DeleteCategory(entity);
            return Ok(res);

        }
    }
}
