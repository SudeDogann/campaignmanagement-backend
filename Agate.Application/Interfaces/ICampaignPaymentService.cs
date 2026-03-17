using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.CampaignPayment;

namespace Agate.Application.Interfaces
{
    public interface ICampaignPaymentService
    {
        Task<CampaignPaymentDto> AddPaymentAsync(CampaignPaymentCreateDto dto);
        Task<List<CampaignPaymentDto>> GetByCampaignIdAsync(int campaignId);
        Task<bool> DeletePaymentAsync(int paymentId);
    }

}
