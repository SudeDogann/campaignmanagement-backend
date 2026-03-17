using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.Campaign
{
    public class CampaignDetailDto
    {
        public int CampaignId { get; set; }
        public string Title { get; set; }

        public string ClientName { get; set; }
        public string ManagerName { get; set; }

        public string CurrentState { get; set; }
        public string Status { get; set; }

        public decimal Budget { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }

        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedFinishDate { get; set; }
        public DateTime? ActualFinishDate { get; set; }

        public List<CampaignStaffDto> AssignedStaff { get; set; }
    }
}
