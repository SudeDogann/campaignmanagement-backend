using Agate.Application.Dtos.Advert;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdvertController : ControllerBase
    {
        private readonly IAdvertService _advertService;

        public AdvertController(IAdvertService advertService)
        {
            _advertService = advertService;
        }

        // GET: api/advert/campaign/5
        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetByCampaign(int campaignId)
        {
            var adverts = await _advertService.GetByCampaignIdAsync(campaignId);
            return Ok(adverts);
        }

        // GET: api/advert/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var advert = await _advertService.GetByIdAsync(id);
            return Ok(advert);
        }

        // POST: api/advert
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdvertCreateDto dto)
        {
            await _advertService.CreateAsync(dto);
            return Ok(new { message = "Advert created successfully" });
        }

        // PUT: api/advert/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AdvertUpdateDto dto)
        {
            await _advertService.UpdateAsync(id, dto);
            return Ok(new { message = "Advert updated successfully" });
        }

        // DELETE: api/advert/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _advertService.DeleteAsync(id);
            return Ok(new { message = "Advert deleted successfully" });
        }
    }
}
