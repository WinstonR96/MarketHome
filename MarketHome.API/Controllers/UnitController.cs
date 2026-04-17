using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Shared.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UnitController : ControllerBase
    {
        private readonly ILogger<UnitController> _logger;
        private readonly IUnidadMedidaService _service;

        public UnitController(ILogger<UnitController> logger, IUnidadMedidaService service)
        {
            _logger = logger;
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var res = await _service.GetAllUnidadMedida();
            return Ok(res);

        }
    }
}
