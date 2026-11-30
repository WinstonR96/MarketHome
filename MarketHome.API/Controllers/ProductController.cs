using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Shared.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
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
            var res = await _service.GetAllProduct();
            return Ok(res);

        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            var res = await _service.GetProductById(Id);
            return Ok(res);

        }

        [HttpGet]
        [Route("[action]/{IdCategory}")]
        public async Task<IActionResult> GetByCategory(long IdCategory)
        {
            var res = await _service.GetAllProductByCategory(IdCategory);
            return Ok(res);

        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductDTO entity)
        {
            var res = await _service.CreateProduct(entity);
            return Ok(res);

        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] ProductDTO entity)
        {
            var res = await _service.UpdateProduct(entity);
            return Ok(res);

        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Deletebycategory([FromBody] CategoryDTO entity)
        {
            var res = await _service.deleteProductsByCategory(entity.Id);
            return Ok(res);

        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Delete([FromBody] ProductDTO entity)
        {
            var res = await _service.DeleteProduct(entity);
            return Ok(res);
        }
    }
}
