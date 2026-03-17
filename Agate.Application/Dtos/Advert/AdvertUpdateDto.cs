using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.Advert
{
    public class AdvertUpdateDto
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public DateTime TargetCompletionDate { get; set; }
        public decimal EstimatedCost { get; set; }
        public DateTime? CompletionDate { get; set; }
        public DateTime RunDate { get; set; }
    }

}
