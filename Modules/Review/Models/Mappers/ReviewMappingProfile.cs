using AutoMapper;

namespace HotelBookingAPI.Modules.Review.Models.Mappers;

public class ReviewMappingProfile : Profile
{
    public ReviewMappingProfile()
    {
        CreateMap<ReviewCreateDto, ReviewEntity>();
        CreateMap<ReviewEditDto, ReviewEntity>();

        CreateMap<ReviewEntity, ReviewListDto>()
            .ForMember(d => d.UserName,
                o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty));
    }
}
