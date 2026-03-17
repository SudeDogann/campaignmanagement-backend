using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.Campaign;
using Agate.Application.Interfaces;
using Agate.Data;
using Agate.Domain;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace Agate.Application.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly AgateDbContext _context;
        private readonly IMapper _mapper;

        public CampaignService(AgateDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CampaignListDto>> GetAllAsync()
        {
            var campaigns = await _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Manager)
                .ToListAsync();

            return _mapper.Map<List<CampaignListDto>>(campaigns);
        }

        public async Task<CampaignDto> GetByIdAsync(int id)
        {
            var campaign = await _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Manager)
                .FirstOrDefaultAsync(c => c.CampaignId == id);

            if (campaign == null)
                throw new Exception("Campaign not found");

            return _mapper.Map<CampaignDto>(campaign);
        }
        public async Task<CampaignDetailDto> GetDetailByIdAsync(int id)
        {
            var campaign = await _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Manager)
                .Include(c => c.StaffAssignments)
                    .ThenInclude(sa => sa.StaffMember)
                        .ThenInclude(s => s.Grade)
                .FirstOrDefaultAsync(c => c.CampaignId == id);

            if (campaign == null)
                throw new Exception("Campaign not found");

            return _mapper.Map<CampaignDetailDto>(campaign);
        }

        public async Task CreateAsync(CampaignCreateDto dto)
        {
            var entity = _mapper.Map<Campaign>(dto);
            entity.CurrentState = dto.Status;
            entity.Status = Enum.Parse<CampaignStatus>(dto.Status);
            _context.Campaigns.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, CampaignUpdateDto dto)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null)
                throw new Exception("Campaign not found");

            _mapper.Map(dto, campaign);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null)
                throw new Exception("Campaign not found");

            _context.Campaigns.Remove(campaign);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null)
                throw new Exception("Campaign not found");

            campaign.Status = Enum.Parse<CampaignStatus>(status);
            await _context.SaveChangesAsync();
        }
        public async Task<CampaignBudgetCheckDto> CheckBudgetAsync(int campaignId)
        {
            var campaign = await _context.Campaigns
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CampaignId == campaignId);

            if (campaign == null)
                throw new Exception("Campaign not found");

            var difference = campaign.Budget - campaign.ActualCost;
            var isOverBudget = campaign.ActualCost > campaign.Budget;

            return new CampaignBudgetCheckDto
            {
                CampaignId = campaign.CampaignId,
                Budget = campaign.Budget,
                EstimatedCost = campaign.EstimatedCost,
                ActualCost = campaign.ActualCost,
                IsOverBudget = isOverBudget,
                Difference = difference,
                Message = isOverBudget
                    ? $"Budget exceeded by {Math.Abs(difference)}"
                    : $"Remaining budget: {difference}"
            };
             
        }
        public async Task<List<CampaignListDto>> GetByClientIdAsync(int clientId)
        {
            return await _context.Campaigns
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .ProjectTo<CampaignListDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

    }

}
