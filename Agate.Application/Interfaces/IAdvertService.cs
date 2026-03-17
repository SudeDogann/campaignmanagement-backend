using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.Advert;

namespace Agate.Application.Interfaces
{
    public interface IAdvertService
    {
        Task<List<AdvertDto>> GetByCampaignIdAsync(int campaignId);
        Task<AdvertDto> GetByIdAsync(int id);
        Task CreateAsync(AdvertCreateDto dto);
        Task UpdateAsync(int id, AdvertUpdateDto dto);
        Task DeleteAsync(int id);
    }

}
