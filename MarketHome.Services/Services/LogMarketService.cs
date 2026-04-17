using AutoMapper;
using MarketHome.Contracts.DTOs.Request;
using MarketHome.Contracts.DTOs.Response;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infrastructure.Repositories;
using MarketHome.Shared.Handlers;

namespace MarketHome.Services.Services
{
    public class LogMarketService : ILogMarketService
    {
        private readonly IGenericRepository<LogMarket> _repository;
        private readonly ILogMarketRepository _logMarketRepository;
        private readonly IMapper _mapper;

        public LogMarketService(IGenericRepository<LogMarket> repository, ILogMarketRepository logMarketRepository, IMapper mapper)
        {
            _repository = repository;
            _logMarketRepository = logMarketRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDTO<List<LogMarketDTO>>> CreateListLogMarket(List<LogMarketDTO> logMarketDTOs)
        {
            List<LogMarket> resListLog = _mapper.Map<List<LogMarket>>(logMarketDTOs);
            var resLog = resListLog.FirstOrDefault();
            var logExists = await _logMarketRepository.logExists(resLog.Month, resLog.Year, resLog.Quincena);
            if (!logExists)
            {
                var res = await _logMarketRepository.InsertList(resListLog);
                return ResponseDTO<List<LogMarketDTO>>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, logMarketDTOs);
            }
            else
            {
                return ResponseDTO<List<LogMarketDTO>>.Fail(MessageHandler.MSG_LOG_EXISTS);
            }

        }

        public async Task<ResponseDTO<IEnumerable<LogMarketDTO>>> GetAllLogMarket()
        {
            var resList = await _logMarketRepository.GetAllLogMarketInclude();
            if (resList.Any())
            {
                resList = resList.Where(s => s.State == true).ToList();
                var resListDTO = _mapper.Map<IEnumerable<LogMarketDTO>>(resList);
                return ResponseDTO<IEnumerable<LogMarketDTO>>.Ok(MessageHandler.MSG_OK, resListDTO);
            }
            else
            {
                return ResponseDTO<IEnumerable<LogMarketDTO>>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
        }

        public async Task<ResponseDTO<LogMarketDTO>> GetLogMarketById(long Id)
        {
            ResponseDTO<LogMarketDTO> responseDTO = new ResponseDTO<LogMarketDTO>();
            var logRes = await _logMarketRepository.GetLogMarketByIdInclude(Id);
            if (logRes == null || logRes.State == false)
            {
                return ResponseDTO<LogMarketDTO>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
            else
            {
                var logResDTO = _mapper.Map<LogMarketDTO>(logRes);
                return ResponseDTO<LogMarketDTO>.Ok(MessageHandler.MSG_OK, logResDTO);
            }
        }

        public async Task<ResponseDTO<List<LogMarketDTO>>> UpdateLogMarketByMonth(List<LogMarketDTO> logMarketDTOs)
        {
            var logmarkets = _mapper.Map<List<LogMarket>>(logMarketDTOs);
            var logmarket = logmarkets.FirstOrDefault();
            await _logMarketRepository.deleteLogMarket(logmarket.Month, logmarket.Year, logmarket.Quincena);
            await _logMarketRepository.InsertList(logmarkets);
            return ResponseDTO<List<LogMarketDTO>>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, logMarketDTOs);
        }
    }
}