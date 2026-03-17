using System;
using System.ComponentModel.DataAnnotations;

namespace Agate.Application.Dtos.Staff
{
    public class StaffCreateDto
    {
        public string Name { get; set; }
        public string StaffNumber { get; set; }
        public DateTime StartDate { get; set; }
        public int GradeId { get; set; }
    }
}