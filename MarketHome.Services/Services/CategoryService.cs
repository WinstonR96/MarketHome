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
    public class CategoryService : ICategoryService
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
            Category category = _mapper.Map<Category>(categoryDTO);
            await _repository.AddAsync(category);
            await _repository.SaveChangesAsync();
            return ResponseDTO<CategoryDTO>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, categoryDTO);
        }

        public async Task<ResponseDTO<CategoryDTO>> DeleteCategory(CategoryDTO categoryDTO)
        {
            Category category = _mapper.Map<Category>(categoryDTO);
            category.State = false;
            _repository.Delete(category);
            await _repository.SaveChangesAsync();
            return ResponseDTO<CategoryDTO>.Ok(MessageHandler.MSG_DELETE_SUCCES, categoryDTO);
        }

        public async Task<ResponseDTO<IEnumerable<CategoryDTO>>> GetAllCategory()
        {
            var resList = await _repository.GetAllAsync();
            if (resList.Any())
            {
                resList = resList.Where(s => s.State == true).ToList();
                var resListDTO = _mapper.Map<IEnumerable<CategoryDTO>>(resList);
                return ResponseDTO<IEnumerable<CategoryDTO>>.Ok(MessageHandler.MSG_OK, resListDTO);
            }
            else
            {
                return ResponseDTO<IEnumerable<CategoryDTO>>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
        }

        public async Task<ResponseDTO<CategoryDTO>> GetCategoryById(long Id)
        {
            var categoryRes = await _repository.GetByIdAsync(Id);
            if (categoryRes == null || categoryRes.State == false)
            {
                return ResponseDTO<CategoryDTO>.Fail(MessageHandler.MSG_DATA_NOT_FOUND);
            }
            else
            {
                var categoryDTO = _mapper.Map<CategoryDTO>(categoryRes);
                return ResponseDTO<CategoryDTO>.Ok(MessageHandler.MSG_OK, categoryDTO);
            }
        }

        public async Task<ResponseDTO<CategoryDTO>> UpdateCategory(CategoryDTO categoryDTO)
        {
            Category category = _mapper.Map<Category>(categoryDTO);
            category.State = true;
            _repository.Update(category);
            await _repository.SaveChangesAsync();
            return ResponseDTO<CategoryDTO>.Ok(MessageHandler.MSG_REGISTERED_SUCCES, categoryDTO);
        }
    }
}
