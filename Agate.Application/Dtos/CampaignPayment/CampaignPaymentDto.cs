using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.CampaignPayment
{
    public class CampaignPaymentDto
    {
        public int PaymentId { get; set; }
        public int CampaignId { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Description { get; set; }
    }
}
