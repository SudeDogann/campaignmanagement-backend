using Agate.Domain;

namespace Agate.Application.Dtos.Campaign
{
    public class CampaignListDto
    {
        public int CampaignId { get; set; }
        public string Title { get; set; }
        public string ClientName { get; set; }
        public string ManagerName { get; set; }
        public string Status { get; set; }
    }

}
