using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.ConceptNote
{
    public class ConceptNoteCreateDto
    {
        public int CampaignId { get; set; }
        public string Title { get; set; }
        public string TextContent { get; set; }
        public int CreatorStaffId { get; set; }
    }
}
