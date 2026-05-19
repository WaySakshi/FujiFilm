using AutoMapper;
using FujiFilmData.EntityModel;
using FujiFilmModel.EncryptModel;
using FujiFilmModel.RoleModel;
using FujiFilmModel.UserModel;

namespace FujiFilmBusiness.Specifications
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mapping
            CreateMap<User, UserViewModel>().ReverseMap();
            // User List Mapping (for grid/list views)
            CreateMap<User, UserListViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ReverseMap();

            // Role Mapping
            CreateMap<Role, RoleViewModel>().ReverseMap();

            CreateMap<Encrypt, EncryptViewModel>().ReverseMap();
        }
    }
}
