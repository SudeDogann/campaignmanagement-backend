using Agate.Application.Dtos.StaffAssignment;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffAssignmentController : ControllerBase
    {
        private readonly IStaffAssignmentService _staffAssignmentService;

        public StaffAssignmentController(IStaffAssignmentService staffAssignmentService)
        {
            _staffAssignmentService = staffAssignmentService;
        }

        // GET: api/staffassignment/campaign/5
        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetByCampaign(int campaignId)
        {
            var staff = await _staffAssignmentService.GetByCampaignIdAsync(campaignId);
            return Ok(staff);
        }

        // POST: api/staffassignment
        [HttpPost]
        public async Task<IActionResult> AssignStaff([FromBody] StaffAssignmentCreateDto dto)
        {
            try
            {
                var result = await _staffAssignmentService.AssignStaffAsync(dto);
                return Ok(result); // DTO dön
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // DELETE: api/staffassignment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveAssignment(int id)
        {
            await _staffAssignmentService.RemoveStaffAsync(id);
            return Ok(new { message = "Staff assignment removed successfully" });
        }
    }
}

