using Agate.Application.Dtos.Staff;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;

        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        // GET: api/staff
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var staff = await _staffService.GetAllAsync();
            return Ok(staff);
        }

        // GET: api/staff/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await _staffService.GetByIdAsync(id);
            return Ok(staff);
        }

        // POST: api/staff
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StaffCreateDto dto)
        {
            await _staffService.CreateAsync(dto);
            return Ok(new { message = "Staff member created successfully" });
        }

        // PUT: api/staff/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StaffUpdateDto dto)
        {
            await _staffService.UpdateAsync(id, dto);
            return Ok(new { message = "Staff member updated successfully" });
        }

        // DELETE: api/staff/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _staffService.DeleteAsync(id);
            return Ok(new { message = "Staff member deleted successfully" });
        }

        // GET: api/staff/grade/3
        [HttpGet("grade/{gradeId}")]
        public async Task<IActionResult> GetByGrade(int gradeId)
        {
            var staff = await _staffService.GetByGradeAsync(gradeId);
            return Ok(staff);
        }
    }
}
