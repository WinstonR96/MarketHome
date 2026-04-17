using AutoMapper;
using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Shared.Handlers;

namespace MarketHome.Services.Services
{
    public class UnidadMedidaService : IUnidadMedidaService
    {
        private readonly IGenericRepository<UnidadMedida> _repository;
        private readonly IUnidadMedidaRepository _unidadRepository;
        private readonly IMapper _mapper;

        public UnidadMedidaService(IGenericRepository<UnidadMedida> repository, IUnidadMedidaRepository unidadRepository, IMapper mapper)
        {
            _repository = repository;
            _unidadRepository = unidadRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDTO<IEnumerable<UnidadMedidaDTO>>> GetAllUnidadMedida()
        {
            var resList = await _repository.GetAllAsync();
            if (resList.Any())
            {
                resList = resList.Where(s => s.State == true).ToList();
                var resListDTO = _mapper.Map<IEnumerable<UnidadMedidaDTO>>(resList);
                return ResponseDTO<IEnumerable<UnidadMedidaDTO>>.Ok(MessageHandler.MSG_OK, resListDTO);
            }
            else
            {
                return ResponseDTO<IEnumerable<UnidadMedidaDTO>>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
        }
    }
}
