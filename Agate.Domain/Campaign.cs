using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class Campaign
    {
        public int CampaignId { get; set; }
        public int ClientId { get; set; }
        public string Title { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedFinishDate { get; set; }
        public decimal EstimatedCost { get; set; } 
        public decimal ActualCost { get; set; } 
        public DateTime? ActualFinishDate { get; set; }
        public string CurrentState { get; set; } 
        public decimal Budget { get; set; }
        public CampaignStatus Status { get; set; }
        public int ManagerStaffId { get; set; } 
        public Client Client { get; set; }
        public StaffMember Manager { get; set; } 
        public ICollection<StaffAssignment> StaffAssignments { get; set; }
        public ICollection<Advert> Adverts { get; set; }
        public ICollection<CampaignPayment> Payments { get; set; } 
    }
}
