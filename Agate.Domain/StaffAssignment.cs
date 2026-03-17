using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class StaffAssignment
    {
        public int StaffAssignmentId { get; set; }

        public int StaffId { get; set; }
        public StaffMember StaffMember { get; set; }

        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; }
    }

}
