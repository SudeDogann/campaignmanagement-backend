using AutoMapper;
using Agate.Application.Dtos.Staff;
using Agate.Domain;

public class StaffProfile : Profile
{
    public StaffProfile()
    {
        CreateMap<StaffMember, StaffDto>()
            .ForMember(d => d.GradeName,
                o => o.MapFrom(s => s.Grade.Name));

     
        CreateMap<StaffMember, StaffListDto>()
    .ForMember(
        dest => dest.GradeName,
        opt => opt.MapFrom(src => src.Grade.Name)
    );

        CreateMap<StaffCreateDto, StaffMember>();
        CreateMap<StaffUpdateDto, StaffMember>();
    }
}
