using AutoMapper;
using MarketHome.Domain.Models;
using MarketHome.Domain.Request;
using MarketHome.Domain.Response;

namespace MarketHome.Domain
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<AuthDTO, Auth>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.username))
                .ForMember(dest => dest.Pass, opt => opt.MapFrom(src => src.password));

            CreateMap<CategoryDTO, Category>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

            CreateMap<Category, CategoryDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

        }
    }
}
