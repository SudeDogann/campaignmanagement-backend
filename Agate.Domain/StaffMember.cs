using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class StaffMember
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string StaffNumber { get; set; }
        public DateTime StartDate { get; set; }
        public int GradeId { get; set; } 
        public StaffGrade Grade { get; set; }
        public ICollection<StaffAssignment> StaffAssignments { get; set; }
        public ICollection<ClientContact> ClientContacts { get; set; }
        public ICollection<ConceptNote> CreatedConceptNotes { get; set; }
        public ICollection<Campaign> ManagedCampaigns { get; set; }
    }
}
