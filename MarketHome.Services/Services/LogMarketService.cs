using AutoMapper;
using MarketHome.Contracts.DTOs;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure.Repositories;
using MarketHome.TransversalInfraestructure;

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
            ResponseDTO<List<LogMarketDTO>> responseDTO = new ResponseDTO<List<LogMarketDTO>>();
            try
            {
                List<LogMarket> resListLog = _mapper.Map<List<LogMarket>>(logMarketDTOs);
                var resLog = resListLog.FirstOrDefault();
                var logExists = await _logMarketRepository.logExists(resLog.Month, resLog.Year, resLog.Quincena);
                if (!logExists)
                {
                    var res = await _logMarketRepository.InsertList(resListLog);
                    if (res > 0)
                    {
                        responseDTO.error = false;
                        responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                        responseDTO.data = logMarketDTOs;
                    }
                    else
                    {
                        responseDTO.error = false;
                        responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                    }
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_LOG_EXISTS;
                }

                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<IEnumerable<LogMarketDTO>>> GetAllLogMarket()
        {
            ResponseDTO<IEnumerable<LogMarketDTO>> responseDTO = new ResponseDTO<IEnumerable<LogMarketDTO>>();
            try
            {
                var resList = await _logMarketRepository.GetAllLogMarketInclude();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = _mapper.Map<IEnumerable<LogMarketDTO>>(resList);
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

        public async Task<ResponseDTO<LogMarketDTO>> GetLogMarketById(long Id)
        {
            ResponseDTO<LogMarketDTO> responseDTO = new ResponseDTO<LogMarketDTO>();
            try
            {
                var logRes = await _logMarketRepository.GetLogMarketByIdInclude(Id);
                if (logRes == null || logRes.State == false)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var logResDTO = _mapper.Map<LogMarketDTO>(logRes);
                    responseDTO.error = false;
                    responseDTO.data = logResDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<List<LogMarketDTO>>> UpdateLogMarketByMonth(List<LogMarketDTO> logMarketDTOs)
        {
            ResponseDTO<List<LogMarketDTO>> responseDTO = new ResponseDTO<List<LogMarketDTO>>();
            try
            {
                var logmarkets = _mapper.Map<List<LogMarket>>(logMarketDTOs);
                var logmarket = logmarkets.FirstOrDefault();
                var res = await _logMarketRepository.deleteLogMarket(logmarket.Month, logmarket.Year, logmarket.Quincena);
                if (res > 0)
                {
                    var resList = await _logMarketRepository.InsertList(logmarkets);
                    if (resList > 0)
                    {
                        responseDTO.error = false;
                        responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                        responseDTO.data = logMarketDTOs;
                    }
                    else
                    {
                        responseDTO.error = false;
                        responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                    }
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.data = null;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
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
