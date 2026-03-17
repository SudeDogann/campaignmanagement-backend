using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Interfaces
{
    using Agate.Application.Dtos.StaffGrade;

    public interface IStaffGradeService
    {
        Task<List<StaffGradeDto>> GetAllAsync();
    }

}
