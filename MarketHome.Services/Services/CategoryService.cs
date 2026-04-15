using AutoMapper;
using MarketHome.Contracts.DTOs;
using MarketHome.Core.Interfaces.Repositories;
using MarketHome.Core.Interfaces.Services;
using MarketHome.Core.Models;
using MarketHome.Infraestructure.Repositories;
using MarketHome.TransversalInfraestructure;

namespace MarketHome.Services.Services
{
    public class CategoryService: ICategoryService
    {
        private readonly IGenericRepository<Category> _repository;
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(IGenericRepository<Category> repository, IMapper mapper, ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<ResponseDTO<CategoryDTO>> CreateCategory(CategoryDTO categoryDTO)
        {
            ResponseDTO<CategoryDTO> responseDTO = new ResponseDTO<CategoryDTO>();
            try
            {
                Category category = _mapper.Map<Category>(categoryDTO);
                await _repository.AddAsync(category);
                bool isSaved = await _repository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = categoryDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }
                
                
                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<CategoryDTO>> DeleteCategory(CategoryDTO categoryDTO)
        {
            ResponseDTO<CategoryDTO> responseDTO = new ResponseDTO<CategoryDTO>();
            try
            {
                Category category = _mapper.Map<Category>(categoryDTO);
                category.State = false;
                _repository.Delete(category);
                bool isSaved = await _repository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DELETE_SUCCES;
                    responseDTO.data = categoryDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DELETE_FAILED;
                }
                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            
        }

        public async Task<ResponseDTO<IEnumerable<CategoryDTO>>> GetAllCategory()
        {
            ResponseDTO<IEnumerable<CategoryDTO>> responseDTO = new ResponseDTO<IEnumerable<CategoryDTO>>();
            try
            {
                var resList = await _repository.GetAllAsync();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = _mapper.Map<IEnumerable<CategoryDTO>>(resList);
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

        public async Task<ResponseDTO<CategoryDTO>> GetCategoryById(long Id)
        {
            ResponseDTO<CategoryDTO> responseDTO = new ResponseDTO<CategoryDTO>();
            try
            {
                var categoryRes = await _repository.GetByIdAsync(Id);
                if (categoryRes == null || categoryRes.State == false)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var categoryDTO = _mapper.Map<CategoryDTO>(categoryRes);
                    responseDTO.error = false;
                    responseDTO.data = categoryDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<ResponseDTO<CategoryDTO>> UpdateCategory(CategoryDTO categoryDTO)
        {
            ResponseDTO<CategoryDTO> responseDTO = new ResponseDTO<CategoryDTO>();
            try
            {
                Category category = _mapper.Map<Category>(categoryDTO);
                category.State = true;
                _repository.Update(category);
                bool isSaved = await _repository.SaveChangesAsync();
                if (isSaved)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = categoryDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }

                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
