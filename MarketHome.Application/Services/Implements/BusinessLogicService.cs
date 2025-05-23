using AutoMapper;
using MarketHome.Domain.DTOs;
using MarketHome.Domain.Models;
using MarketHome.Infraestructure.Services;
using MarketHome.TransversalInfraestructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MarketHome.Application.Services.Implements
{
    public class BusinessLogicService : IBusinessLogicService
    {
        private readonly ILogger<BusinessLogicService> logger;
        private readonly IMapper mapper;
        private readonly IAuthService authService;
        private readonly ICategoryService categoryService;
        private readonly IProductService productService;
        private readonly ILogMarketService logMarketService;
        private readonly IUserService userService;
        private readonly IUnidadMedidaService unidadMedidaService;

        public BusinessLogicService(ILogger<BusinessLogicService> logger, IMapper mapper, IAuthService authService, ICategoryService categoryService, IProductService productService, ILogMarketService logMarketService, IUserService userService, IUnidadMedidaService unidadMedidaService)
        {
            this.logger = logger;
            this.mapper = mapper;
            this.authService = authService;
            this.categoryService = categoryService;
            this.productService = productService;
            this.logMarketService = logMarketService;
            this.userService = userService;
            this.unidadMedidaService = unidadMedidaService;
        }

        public async Task<ResponseDTO<CategoryDTO>> CreateCategory(CategoryDTO categoryDTO)
        {
            ResponseDTO<CategoryDTO> responseDTO = new ResponseDTO<CategoryDTO>();
            try
            {
                var category = mapper.Map<Category>(categoryDTO);
                var res = await categoryService.Insert(category);
                if (res > 0)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = categoryDTO;
                }
                else
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }
                return responseDTO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<List<LogMarketDTO>>> CreateListLogMarket(List<LogMarketDTO> logMarketDTOs)
        {
            ResponseDTO<List<LogMarketDTO>> responseDTO = new ResponseDTO<List<LogMarketDTO>>();
            try
            {
                var resListLog = mapper.Map<List<LogMarket>>(logMarketDTOs);
                var resLog = resListLog.FirstOrDefault();
                var logExists = await logMarketService.logExists(resLog.Month, resLog.Year, resLog.Quincena);
                if (!logExists)
                {
                    var res = await logMarketService.InsertList(resListLog);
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

        public async Task<ResponseDTO<ProductDTO>> CreateProduct(ProductDTO productDTO)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var product = mapper.Map<Product>(productDTO);
                var res = await productService.Insert(product);
                if (res > 0)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = productDTO;
                }
                else
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }

                return responseDTO;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<long>> CreateUser(UserDTO userDTO)
        {
            ResponseDTO<long> responseDTO = new ResponseDTO<long>();
            try
            {
                var user = mapper.Map<User>(userDTO);
                user.State = true;
                var res = await userService.Insert(user);
                if(res > 0)
                {
                    responseDTO.error = false;
                    responseDTO.data = res;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                }
                return responseDTO;
            }catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResponseDTO<CategoryDTO>> DeleteCategory(CategoryDTO categoryDTO)
        {
            ResponseDTO<CategoryDTO> responseDTO = new ResponseDTO<CategoryDTO>();
            try
            {
                var category = mapper.Map<Category>(categoryDTO);
                category.State = false;
                var res = await categoryService.Update(category);
                if (res == null)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DELETE_FAILED;
                }
                else
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DELETE_SUCCES;
                    responseDTO.data = categoryDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<ResponseDTO<ProductDTO>> DeleteProduct(ProductDTO categoryDTO)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var product = mapper.Map<Product>(categoryDTO);
                product.State = false;
                var res = await productService.Update(product);
                if (res == null)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DELETE_FAILED;
                }
                else
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DELETE_SUCCES;
                    responseDTO.data = categoryDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<ResponseDTO<long>> deleteProductsByCategory(long IdCategory)
        {
            ResponseDTO<long> responseDTO = new ResponseDTO<long>();
            try
            {
                var res = await productService.deleteProductsByCategory(IdCategory);
                if(res > 0)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DELETE_SUCCES;
                    responseDTO.data = res;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DELETE_FAILED;
                }
            }catch(Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<IEnumerable<CategoryDTO>>> GetAllCategory()
        {
            ResponseDTO<IEnumerable<CategoryDTO>> responseDTO = new ResponseDTO<IEnumerable<CategoryDTO>>();
            try
            {
                var resList = await categoryService.GetAll();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = mapper.Map<IEnumerable<CategoryDTO>>(resList);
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

        public async Task<ResponseDTO<IEnumerable<LogMarketDTO>>> GetAllLogMarket()
        {
            ResponseDTO<IEnumerable<LogMarketDTO>> responseDTO = new ResponseDTO<IEnumerable<LogMarketDTO>>();
            try
            {
                var resList = await logMarketService.GetAllLogMarketInclude();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = mapper.Map<IEnumerable<LogMarketDTO>>(resList);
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

        public async Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProduct()
        {
            ResponseDTO<IEnumerable<ProductDTO>> responseDTO = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var resList = await productService.GetAllProductInclude();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = mapper.Map<IEnumerable<ProductDTO>>(resList);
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

        public async Task<ResponseDTO<IEnumerable<ProductDTO>>> GetAllProductByCategory(long idCategory)
        {
            ResponseDTO<IEnumerable<ProductDTO>> responseDTO = new ResponseDTO<IEnumerable<ProductDTO>>();
            try
            {
                var resList = await productService.GetAllProductByCategory(idCategory);
                var resListDTO = mapper.Map<IEnumerable<ProductDTO>>(resList);
                if (resList.Any())
                {                    
                    responseDTO.error = false;
                    responseDTO.data = resListDTO;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                    responseDTO.data = resListDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<ResponseDTO<IEnumerable<UnidadMedidaDTO>>> GetAllUnidadMedida()
        {
            ResponseDTO<IEnumerable<UnidadMedidaDTO>> responseDTO = new ResponseDTO<IEnumerable<UnidadMedidaDTO>>();
            try
            {
                var resList = await unidadMedidaService.GetAll();
                if (resList.Any())
                {
                    resList = resList.Where(s => s.State == true).ToList();
                    var resListDTO = mapper.Map<IEnumerable<UnidadMedidaDTO>>(resList);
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
                var categoryRes = await categoryService.GetById(Id);
                if (categoryRes == null || categoryRes.State == false)
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var categoryDTO = mapper.Map<CategoryDTO>(categoryRes);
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

        public async Task<ResponseDTO<LogMarketDTO>> GetLogMarketById(long Id)
        {
            ResponseDTO<LogMarketDTO> responseDTO = new ResponseDTO<LogMarketDTO>();
            try
            {
                var logRes = await logMarketService.GetLogMarketyIdInclude(Id);
                if (logRes == null || logRes.State == false)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var logResDTO = mapper.Map<LogMarketDTO>(logRes);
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

        public async Task<ResponseDTO<ProductDTO>> GetProductById(long Id)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var productRes = await productService.GetProductByIdInclude(Id);
                if (productRes == null || productRes.State == false)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var productDTO = mapper.Map<ProductDTO>(productRes);
                    responseDTO.error = false;
                    responseDTO.data = productDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<UserDTO>> GetUserById(long Id)
        {
            ResponseDTO<UserDTO> responseDTO = new ResponseDTO<UserDTO>();
            try
            {
                var user = await userService.getByIdAuth(Id);
                if(user == null)
                {
                    responseDTO.error = false;
                    responseDTO.data = null;
                    responseDTO.message = MessageHandler.MSG_DATA_NOT_FOUND;
                }
                else
                {
                    var responseUserDTO = mapper.Map<UserDTO>(user);
                    responseDTO.error = false;
                    responseDTO.data = responseUserDTO;
                    responseDTO.message = null;
                }
            }catch(Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<string>> InsertUserAuth(RequestEncrypDTO entity)
        {
            ResponseDTO<string> responseDTO = new ResponseDTO<string>();
            try
            {
                var stringEntity = Utils.Base64Decode(entity.data); 
                var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
                var userExists = await authService.userExists(entityAuth.username);
                if (userExists)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_USERExists;
                }
                else
                {
                    entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                    var request = mapper.Map<Auth>(entityAuth);
                    var response = await authService.Insert(request);
                    if (response > 0)
                    {
                        responseDTO.error = false;
                        responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    }
                    else
                    {
                        responseDTO.error = true;
                        responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                    }
                }                           
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return responseDTO;            

        }

        public async Task<ResponseDTO<AuthDTO>> Login(RequestEncrypDTO entity)
        {
            ResponseDTO<AuthDTO> responseDTO = new ResponseDTO<AuthDTO>();
            try
            {
                var stringEntity = Utils.Base64Decode(entity.data);
                var entityAuth = JsonSerializer.Deserialize<AuthDTO>(stringEntity);
                entityAuth.password = Utils.ComputeSha256Hash(entityAuth.password);
                var response = await authService.login(entityAuth.username, entityAuth.password);
                if (response != null)
                {
                    var responseAuthDto = mapper.Map<AuthDTO>(response);
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_LOGIN_SUCCES;
                    responseDTO.data = responseAuthDto;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_LOGIN_FAILED;
                    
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
                var category = mapper.Map<Category>(categoryDTO);
                category.State = true;
                var res = await categoryService.Update(category);
                if (res == null)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }
                else
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = categoryDTO;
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
                var logmarkets = mapper.Map<List<LogMarket>>(logMarketDTOs);
                var logmarket = logmarkets.FirstOrDefault();
                var res = await logMarketService.deleteLogMarket(logmarket.Month, logmarket.Year, logmarket.Quincena);
                if(res > 0)
                {
                    var resList = await logMarketService.InsertList(logmarkets);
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
                    responseDTO.message= MessageHandler.MSG_REGISTERED_FAILED;
                }
            }catch(Exception ex)
            {
                throw ex;
            }
            return responseDTO;
        }

        public async Task<ResponseDTO<ProductDTO>> UpdateProduct(ProductDTO productDTO)
        {
            ResponseDTO<ProductDTO> responseDTO = new ResponseDTO<ProductDTO>();
            try
            {
                var product = mapper.Map<Product>(productDTO);
                product.State = true;
                var res = await productService.Update(product);
                if (res == null)
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_FAILED;
                }
                else
                {
                    responseDTO.error = false;
                    responseDTO.message = MessageHandler.MSG_REGISTERED_SUCCES;
                    responseDTO.data = productDTO;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return responseDTO;
        }

        public async Task<ResponseDTO<long>> UpdateUser(UserDTO userDTO)
        {
            ResponseDTO<long> responseDTO = new ResponseDTO<long>();
            try
            {
                var user = mapper.Map<User>(userDTO);
                user.State = true;
                var res = await userService.Update(user);
                if (res != null)
                {
                    responseDTO.error = false;
                    responseDTO.data = res.Id;
                }
                else
                {
                    responseDTO.error = true;
                    responseDTO.message = MessageHandler.MSG_ERROR_DESCRIPTION;
                }
                return responseDTO;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
