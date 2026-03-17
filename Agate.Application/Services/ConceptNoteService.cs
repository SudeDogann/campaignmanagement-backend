using Agate.Application.Dtos.ConceptNote;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class ConceptNoteService : IConceptNoteService
{
    private readonly AgateDbContext _context;

    public ConceptNoteService(AgateDbContext context)
    {
        _context = context;
    }

    public async Task<List<ConceptNoteDto>> GetByCampaignIdAsync(int campaignId)
    {
        return await _context.ConceptNotes
            .Where(n => n.CampaignId == campaignId)
            .Include(n => n.Campaign)
            .Include(n => n.Creator)
            .Select(n => new ConceptNoteDto
            {
                NoteId = n.NoteId,
                CampaignId = n.CampaignId,
                CampaignTitle = n.Campaign.Title,
                CreatorStaffId = n.CreatorStaffId,
                CreatorName = n.Creator.Name,
                Title = n.Title,
                TextContent = n.TextContent,
                CreationDateTime = n.CreationDateTime
            })
            .ToListAsync();
    }

    public async Task<ConceptNoteDto> GetByIdAsync(int id)
    {
        var note = await _context.ConceptNotes
            .Include(n => n.Campaign)
            .Include(n => n.Creator)
            .FirstOrDefaultAsync(n => n.NoteId == id);

        if (note == null)
            throw new Exception("Concept note not found");

        return new ConceptNoteDto
        {
            NoteId = note.NoteId,
            CampaignId = note.CampaignId,
            CampaignTitle = note.Campaign.Title,
            CreatorStaffId = note.CreatorStaffId,
            CreatorName = note.Creator.Name,
            Title = note.Title,
            TextContent = note.TextContent,
            CreationDateTime = note.CreationDateTime
        };
    }

    public async Task CreateAsync(ConceptNoteCreateDto dto)
    {
        var campaignExists = await _context.Campaigns
            .AnyAsync(c => c.CampaignId == dto.CampaignId);

        if (!campaignExists)
            throw new Exception("Campaign not found");

        var staffExists = await _context.StaffMembers
            .AnyAsync(s => s.StaffId == dto.CreatorStaffId);

        if (!staffExists)
            throw new Exception("Creator staff not found");

        var note = new ConceptNote
        {
            CampaignId = dto.CampaignId,
            Title = dto.Title,
            TextContent = dto.TextContent,
            CreatorStaffId = dto.CreatorStaffId,
            CreationDateTime = DateTime.UtcNow
        };

        _context.ConceptNotes.Add(note);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, ConceptNoteUpdateDto dto)
    {
        var note = await _context.ConceptNotes.FindAsync(id);
        if (note == null)
            throw new Exception("Concept note not found");

        note.Title = dto.Title;
        note.TextContent = dto.TextContent;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var note = await _context.ConceptNotes.FindAsync(id);
        if (note == null)
            throw new Exception("Concept note not found");

        _context.ConceptNotes.Remove(note);
        await _context.SaveChangesAsync();
    }
}

