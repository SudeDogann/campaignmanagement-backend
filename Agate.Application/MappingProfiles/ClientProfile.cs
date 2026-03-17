using Agate.Application.Dtos.Client;
using Agate.Domain;
using AutoMapper;

public class ClientProfile : Profile
{
    public ClientProfile()
    {
        CreateMap<Client, ClientListDto>()
     .ForMember(d => d.Address, o => o.MapFrom(s => s.Address))
     .ForMember(d => d.ContactDetails, o => o.MapFrom(s => s.ContactDetails));

        CreateMap<Client, ClientDto>();

        CreateMap<ClientCreateDto, Client>();
        CreateMap<ClientUpdateDto, Client>();
    }
}
