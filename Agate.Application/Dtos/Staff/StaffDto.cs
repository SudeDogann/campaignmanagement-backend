using System;

namespace Agate.Application.Dtos.Staff
{
    public class StaffDto
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string StaffNumber { get; set; }
        public DateTime StartDate { get; set; }

        public int GradeId { get; set; }
        public string GradeName { get; set; }
    }
}