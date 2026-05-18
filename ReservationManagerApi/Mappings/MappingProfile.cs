using AutoMapper;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Models;

namespace ReservationManagerApi.Mappings;

/// <summary>
/// Entity と DTO の変換定義（AutoMapper）
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserResponse>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

        CreateMap<Resource, ResourceResponse>();

        CreateMap<Reservation, ReservationResponse>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
            .ForMember(dest => dest.ResourceName, opt => opt.MapFrom(src => src.Resource != null ? src.Resource.Name : null));
    }
}
