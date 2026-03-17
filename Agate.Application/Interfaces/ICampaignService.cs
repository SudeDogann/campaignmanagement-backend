using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.Campaign;

namespace Agate.Application.Interfaces
{
    public interface ICampaignService // Buraya "public" ekledik
    {
        Task<List<CampaignListDto>> GetAllAsync();
        Task<CampaignDto> GetByIdAsync(int id);
        Task CreateAsync(CampaignCreateDto dto);
        Task UpdateAsync(int id, CampaignUpdateDto dto);
        Task DeleteAsync(int id);
        Task UpdateStatusAsync(int id, string status);
        Task<CampaignDetailDto> GetDetailByIdAsync(int id);
        Task<CampaignBudgetCheckDto> CheckBudgetAsync(int campaignId);
        Task<List<CampaignListDto>> GetByClientIdAsync(int clientId);
    }
}
