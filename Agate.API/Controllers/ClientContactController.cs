using Agate.Application.Dtos.ClientContact;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientContactController : ControllerBase
    {
        private readonly IClientContactService _clientContactService;

        public ClientContactController(IClientContactService clientContactService)
        {
            _clientContactService = clientContactService;
        }

        // GET: api/clientcontact/client/5
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetByClient(int clientId)
        {
            var contacts = await _clientContactService.GetByClientIdAsync(clientId);
            return Ok(contacts);
        }

        // POST: api/clientcontact
        [HttpPost]
        public async Task<IActionResult> AssignStaff([FromBody] ClientContactCreateDto dto)
        {
            await _clientContactService.AssignContactAsync(dto);
            return Ok(new { message = "Staff assigned to client successfully" });
        }

        // DELETE: api/clientcontact/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            await _clientContactService.RemoveContactAsync(id);
            return Ok(new { message = "Client contact removed successfully" });
        }
    }
}
