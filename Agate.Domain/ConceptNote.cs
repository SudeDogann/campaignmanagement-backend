using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class ConceptNote
    {
        public int NoteId { get; set; }
        public int CampaignId { get; set; } 
        public string Title { get; set; }
        public string TextContent { get; set; } 
        public int CreatorStaffId { get; set; } 
        public DateTime CreationDateTime { get; set; }  
        public Campaign Campaign { get; set; }
        public StaffMember Creator { get; set; }
    }
}
