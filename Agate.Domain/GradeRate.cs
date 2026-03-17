using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class GradeRate
    {
        public int GradeRateId { get; set; }
        public int GradeId { get; set; }
        public decimal Rate { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime? FinishDate { get; set; } 
        public StaffGrade Grade { get; set; }
    }
}
