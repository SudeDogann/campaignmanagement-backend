using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StaffGradeController : ControllerBase
{
    private readonly IStaffGradeService _service;

    public StaffGradeController(IStaffGradeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }
}
