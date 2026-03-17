using AutoMapper;
using AutoMapper.QueryableExtensions;
using Agate.Application.Dtos.Client;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class ClientService : IClientService
{
    private readonly AgateDbContext _context;
    private readonly IMapper _mapper;

    public ClientService(AgateDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ClientListDto>> GetAllAsync()
    {
        return await _context.Clients
            .AsNoTracking()
            .ProjectTo<ClientListDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClientId == id);

        if (client == null)
            return null;

        return _mapper.Map<ClientDto>(client);
    }

    public async Task<ClientDto> CreateAsync(ClientCreateDto dto)
    {
        var client = _mapper.Map<Client>(dto);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return _mapper.Map<ClientDto>(client);
    }

    public async Task<ClientDto?> UpdateAsync(int id, ClientUpdateDto dto)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null)
            return null;

        _mapper.Map(dto, client);
        await _context.SaveChangesAsync();

        return _mapper.Map<ClientDto>(client);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var hasCampaigns = await _context.Campaigns
       .AnyAsync(x => x.ClientId == id);

        if (hasCampaigns)
            throw new Exception("Cannot delete client with existing campaigns");

        var client = await _context.Clients.FindAsync(id);
        if (client == null)
            return false;

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return true;
    }
}
