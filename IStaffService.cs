using System.Collections.Generic;
using System.Threading.Tasks;
using Agate.API.Dtos.Staff;

namespace Agate.Application.Interfaces
{
    public interface IStaffService
    {
        Task<List<StaffDto>> GetAllAsync();
        Task<StaffDto> GetByIdAsync(int id);
        Task<StaffDto> CreateAsync(StaffCreateDto dto);
        Task<bool> UpdateAsync(int id, StaffUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
