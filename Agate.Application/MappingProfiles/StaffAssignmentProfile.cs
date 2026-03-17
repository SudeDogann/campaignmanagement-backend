using AutoMapper;
using Agate.Application.Dtos.StaffAssignment;
using Agate.Domain;

public class StaffAssignmentProfile : Profile
{
    public StaffAssignmentProfile()
    {
        CreateMap<StaffAssignment, StaffAssignmentDto>()
            .ForMember(d => d.StaffName,
                o => o.MapFrom(s => s.StaffMember.Name))
            .ForMember(d => d.CampaignTitle,
                o => o.MapFrom(s => s.Campaign.Title));
    }
}
