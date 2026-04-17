using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Shared.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace MarketHome.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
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
            var res = await service.GetAllLogMarket();
            return Ok(res);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(long Id)
        {
            var res = await service.GetLogMarketById(Id);
            return Ok(res);

        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] List<LogMarketDTO> entity)
        {
            var res = await service.CreateListLogMarket(entity);
            return Ok(res);

        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] List<LogMarketDTO> entity)
        {
            var res = await service.UpdateLogMarketByMonth(entity);
            return Ok(res);

        }
    }
}
