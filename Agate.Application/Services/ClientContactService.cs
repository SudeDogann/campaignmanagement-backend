using Agate.Application.Dtos.ClientContact;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class ClientContactService : IClientContactService
{
    private readonly AgateDbContext _context;

    public ClientContactService(AgateDbContext context)
    {
        _context = context;
    }

    public async Task<ClientContactDto> AssignContactAsync(ClientContactCreateDto dto)
    {
        // 1️⃣ Client var mı?
        var client = await _context.Clients
            .FirstOrDefaultAsync(x => x.ClientId == dto.ClientId);

        if (client == null)
            throw new Exception("Client not found");

        // 2️⃣ Staff var mı?
        var staff = await _context.StaffMembers
            .FirstOrDefaultAsync(x => x.StaffId == dto.StaffId);

        if (staff == null)
            throw new Exception("Staff not found");

        // 3️⃣ Aynı ilişki daha önce var mı?
        var exists = await _context.ClientContacts.AnyAsync(x =>
            x.ClientId == dto.ClientId &&
            x.StaffId == dto.StaffId);

        if (exists)
            throw new Exception("This staff is already assigned as contact for this client");

        // 4️⃣ Oluştur
        var entity = new ClientContact
        {
            ClientId = dto.ClientId,
            StaffId = dto.StaffId
        };

        _context.ClientContacts.Add(entity);
        await _context.SaveChangesAsync();

        // 5️⃣ DTO için tekrar include ile çek
        var result = await _context.ClientContacts
            .Include(x => x.Client)
            .Include(x => x.StaffMember)
            .FirstAsync(x => x.ClientContactId == entity.ClientContactId);

        return new ClientContactDto
        {
            ClientContactId = result.ClientContactId,
            ClientId = result.ClientId,
            ClientName = result.Client.Name,
            StaffId = result.StaffId,
            StaffName = result.StaffMember.Name
        };
    }

    public async Task<bool> RemoveContactAsync(int clientContactId)
    {
        var contact = await _context.ClientContacts
            .FirstOrDefaultAsync(x => x.ClientContactId == clientContactId);

        if (contact == null)
            return false;

        _context.ClientContacts.Remove(contact);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ClientContactDto>> GetByClientIdAsync(int clientId)
    {
        return await _context.ClientContacts
            .Where(x => x.ClientId == clientId)
            .Include(x => x.Client)
            .Include(x => x.StaffMember)
            .Select(x => new ClientContactDto
            {
                ClientContactId = x.ClientContactId,
                ClientId = x.ClientId,
                ClientName = x.Client.Name,
                StaffId = x.StaffId,
                StaffName = x.StaffMember.Name
            })
            .ToListAsync();
    }
}

