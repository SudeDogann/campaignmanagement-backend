using Agate.Domain;

namespace Agate.Application.Dtos.Campaign
{
    public class CampaignCreateDto
    {
        public int ClientId { get; set; }
        public string Title { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedFinishDate { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal Budget { get; set; }
        public int ManagerStaffId { get; set; }
        public string Status { get; set; }
    }

}
