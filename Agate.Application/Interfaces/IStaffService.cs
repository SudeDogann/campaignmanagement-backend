using Agate.Application.Dtos.Staff;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agate.Application.Interfaces
{
    public interface IStaffService
    {
        Task<List<StaffListDto>> GetAllAsync();
        Task<StaffDto?> GetByIdAsync(int id);
        Task<StaffDto> CreateAsync(StaffCreateDto dto);
        Task<StaffDto?> UpdateAsync(int id, StaffUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<StaffListDto>> GetByGradeAsync(int gradeId);
    }
}