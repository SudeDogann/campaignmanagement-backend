using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.Campaign
{
    public class CampaignBudgetCheckDto
    {
        public int CampaignId { get; set; }

        public decimal Budget { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }

        public bool IsOverBudget { get; set; }
        public decimal Difference { get; set; }

        public string Message { get; set; }
    }
}
