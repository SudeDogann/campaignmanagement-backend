using Agate.Application.Dtos.CampaignPayment;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampaignPaymentController : ControllerBase
    {
        private readonly ICampaignPaymentService _campaignPaymentService;

        public CampaignPaymentController(ICampaignPaymentService campaignPaymentService)
        {
            _campaignPaymentService = campaignPaymentService;
        }

        // GET: api/campaignpayment/campaign/5
        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetByCampaign(int campaignId)
        {
            var payments = await _campaignPaymentService.GetByCampaignIdAsync(campaignId);
            return Ok(payments);
        }

        // POST: api/campaignpayment
        [HttpPost]
        public async Task<IActionResult> AddPayment([FromBody] CampaignPaymentCreateDto dto)
        {
            var payment = await _campaignPaymentService.AddPaymentAsync(dto);
            return Ok(payment);
        }

        // DELETE: api/campaignpayment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _campaignPaymentService.DeletePaymentAsync(id);

            if (!success)
                return NotFound(new { message = "Payment not found" });

            return Ok(new { message = "Payment deleted successfully" });
        }
    }
}
