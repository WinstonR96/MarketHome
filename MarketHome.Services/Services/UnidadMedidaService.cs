using AutoMapper;
using MarketHome.Contracts.DTOs;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.TransversalInfraestructure;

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
            ResponseDTO<IEnumerable<UnidadMedidaDTO>> responseDTO = new ResponseDTO<IEnumerable<UnidadMedidaDTO>>();
            try
            {
                var resList = await _repository.GetAllAsync();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = _mapper.Map<IEnumerable<UnidadMedidaDTO>>(resList);
                    responseDTO.error = false;
                    responseDTO.data = resListDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }
    }
}
