using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.StaffAssignment;

namespace Agate.Application.Interfaces
{
    public interface IStaffAssignmentService
    {
        Task<StaffAssignmentDto> AssignStaffAsync(StaffAssignmentCreateDto dto);
        Task<bool> RemoveStaffAsync(int staffAssignmentId);
        Task<List<StaffAssignmentDto>> GetByCampaignIdAsync(int campaignId);
    }
}
