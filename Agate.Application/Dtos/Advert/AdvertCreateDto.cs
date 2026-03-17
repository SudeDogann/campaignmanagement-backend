using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.Advert
{
    public class AdvertCreateDto
    {
        public int CampaignId { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public DateTime TargetCompletionDate { get; set; }
        public decimal EstimatedCost { get; set; }
        public DateTime RunDate { get; set; }
    }
}
