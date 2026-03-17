using Agate.Application.Dtos.Campaign;
using Agate.Domain;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class CampaignProfile : Profile
{
    public CampaignProfile()
    {
        CreateMap<Campaign, CampaignListDto>()
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client.Name))
            .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager.Name))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Campaign, CampaignDto>()
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client.Name))
            .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager.Name))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<CampaignCreateDto, Campaign>()
            .ForMember(d => d.Status,
                o => o.MapFrom(s => Enum.Parse<CampaignStatus>(s.Status)));

        CreateMap<CampaignUpdateDto, Campaign>()
            .ForMember(d => d.Status,
                o => o.MapFrom(s => Enum.Parse<CampaignStatus>(s.Status)));

        CreateMap<Campaign, CampaignDetailDto>()
    .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client.Name))
    .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager.Name))
    .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
    .ForMember(d => d.AssignedStaff, o => o.MapFrom(s =>
        s.StaffAssignments.Select(sa => new CampaignStaffDto
        {
            StaffId = sa.StaffMember.StaffId,
            Name = sa.StaffMember.Name,
            GradeName = sa.StaffMember.Grade.Name
        })
    ));

    }
}


