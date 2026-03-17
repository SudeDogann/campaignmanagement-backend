using Agate.Application.Dtos.Advert;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using Microsoft.EntityFrameworkCore;

public class AdvertService : IAdvertService
{
    private readonly AgateDbContext _context;

    public AdvertService(AgateDbContext context)
    {
        _context = context;
    }

    public async Task<List<AdvertDto>> GetByCampaignIdAsync(int campaignId)
    {
        return await _context.Adverts
            .Where(a => a.CampaignId == campaignId)
            .Include(a => a.Campaign)
            .Select(a => new AdvertDto
            {
                AdvertId = a.AdvertId,
                CampaignId = a.CampaignId,
                CampaignTitle = a.Campaign.Title,
                Title = a.Title,
                Type = a.Type,
                TargetCompletionDate = a.TargetCompletionDate,
                EstimatedCost = a.EstimatedCost,
                CompletionDate = a.CompletionDate,
                RunDate = a.RunDate
            })
            .ToListAsync();
    }

    public async Task<AdvertDto> GetByIdAsync(int id)
    {
        var advert = await _context.Adverts
            .Include(a => a.Campaign)
            .FirstOrDefaultAsync(a => a.AdvertId == id);

        if (advert == null)
            throw new Exception("Advert not found");

        return new AdvertDto
        {
            AdvertId = advert.AdvertId,
            CampaignId = advert.CampaignId,
            CampaignTitle = advert.Campaign.Title,
            Title = advert.Title,
            Type = advert.Type,
            TargetCompletionDate = advert.TargetCompletionDate,
            EstimatedCost = advert.EstimatedCost,
            CompletionDate = advert.CompletionDate,
            RunDate = advert.RunDate
        };
    }

    public async Task CreateAsync(AdvertCreateDto dto)
    {
        var campaignExists = await _context.Campaigns
            .AnyAsync(c => c.CampaignId == dto.CampaignId);

        if (!campaignExists)
            throw new Exception("Campaign not found");

        var advert = new Advert
        {
            CampaignId = dto.CampaignId,
            Title = dto.Title,
            Type = dto.Type,
            TargetCompletionDate = dto.TargetCompletionDate,
            EstimatedCost = dto.EstimatedCost,
            RunDate = dto.RunDate
        };

        _context.Adverts.Add(advert);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, AdvertUpdateDto dto)
    {
        var advert = await _context.Adverts.FindAsync(id);
        if (advert == null)
            throw new Exception("Advert not found");

        advert.Title = dto.Title;
        advert.Type = dto.Type;
        advert.TargetCompletionDate = dto.TargetCompletionDate;
        advert.EstimatedCost = dto.EstimatedCost;
        advert.CompletionDate = dto.CompletionDate;
        advert.RunDate = dto.RunDate;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var advert = await _context.Adverts.FindAsync(id);
        if (advert == null)
            throw new Exception("Advert not found");

        _context.Adverts.Remove(advert);
        await _context.SaveChangesAsync();
    }
}
