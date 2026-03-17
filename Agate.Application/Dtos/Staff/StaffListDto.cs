using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.Staff
{
    public class StaffListDto
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string StaffNumber { get; set; }

        public DateTime StartDate { get; set; }

        public int GradeId { get; set; }
        public string GradeName { get; set; }
    }

}
