using Agate.Domain;

namespace Agate.Application.Dtos.Campaign
{
    public class CampaignUpdateDto
    {
        public string Title { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedFinishDate { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }
        public DateTime? ActualFinishDate { get; set; }
        public string CurrentState { get; set; }
        public decimal Budget { get; set; }
        public string Status { get; set; }
    }

}
