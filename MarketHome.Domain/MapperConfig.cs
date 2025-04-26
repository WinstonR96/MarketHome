using AutoMapper;
using MarketHome.Domain.Models;
using MarketHome.Domain.Request;

namespace MarketHome.Domain
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<AuthDTO, Auth>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.username))
                .ForMember(dest => dest.Pass, opt => opt.MapFrom(src => src.password));
        }
    }
}
