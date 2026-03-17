using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class StaffGrade
    {
        public int GradeId { get; set; }
        public string Name { get; set; } 
        public ICollection<GradeRate> GradeRates { get; set; }
        public ICollection<StaffMember> StaffMembers { get; set; }
    }
}
