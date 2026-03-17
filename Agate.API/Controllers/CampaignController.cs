using Agate.Application.Dtos.Campaign;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampaignController : ControllerBase
    {
        private readonly ICampaignService _campaignService;

        public CampaignController(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        // GET: api/campaign
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var campaigns = await _campaignService.GetAllAsync();
            return Ok(campaigns);
        }

        // GET: api/campaign/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var campaign = await _campaignService.GetByIdAsync(id);
            return Ok(campaign);
        }
        [HttpGet("{id}/detail")]
        public async Task<IActionResult> GetDetail(int id)
        {
            var campaign = await _campaignService.GetDetailByIdAsync(id);
            return Ok(campaign);
        }
        [HttpGet("{id}/check-budget")]
        public async Task<IActionResult> CheckBudget(int id)
        {
            var result = await _campaignService.CheckBudgetAsync(id);
            return Ok(result);
        }
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetByClient(int clientId)
        {
            var campaigns = await _campaignService.GetByClientIdAsync(clientId);
            return Ok(campaigns);
        }


        // POST: api/campaign
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CampaignCreateDto dto)
        {
            await _campaignService.CreateAsync(dto);
            return Ok(new { message = "Campaign created successfully" });
        }

        // PUT: api/campaign/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CampaignUpdateDto dto)
        {
            await _campaignService.UpdateAsync(id, dto);
            return Ok(new { message = "Campaign updated successfully" });
        }

        // DELETE: api/campaign/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _campaignService.DeleteAsync(id);
            return Ok(new { message = "Campaign deleted successfully" });
        }

        // PATCH: api/campaign/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] CampaignStatusUpdateDto dto)
        {
            await _campaignService.UpdateStatusAsync(id, dto.Status);
            return Ok(new { message = "Campaign status updated successfully" });
        }

    }
}
