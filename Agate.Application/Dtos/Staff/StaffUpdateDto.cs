using System.ComponentModel.DataAnnotations;

namespace Agate.Application.Dtos.Staff
{
    public class StaffUpdateDto
    {
        public string Name { get; set; }
        public int GradeId { get; set; }
    }
}
