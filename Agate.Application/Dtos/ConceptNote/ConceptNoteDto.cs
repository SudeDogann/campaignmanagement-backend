using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.ConceptNote
{
    public class ConceptNoteDto
    {
        public int NoteId { get; set; }
        public int CampaignId { get; set; }
        public string CampaignTitle { get; set; }

        public int CreatorStaffId { get; set; }
        public string CreatorName { get; set; }

        public string Title { get; set; }
        public string TextContent { get; set; }
        public DateTime CreationDateTime { get; set; }
    }

}
