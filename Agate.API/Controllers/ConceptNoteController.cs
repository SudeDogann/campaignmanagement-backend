using Agate.Application.Dtos.ConceptNote;
using Agate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Agate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConceptNoteController : ControllerBase
    {
        private readonly IConceptNoteService _conceptNoteService;

        public ConceptNoteController(IConceptNoteService conceptNoteService)
        {
            _conceptNoteService = conceptNoteService;
        }

        // GET: api/conceptnote/campaign/5
        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetByCampaign(int campaignId)
        {
            var notes = await _conceptNoteService.GetByCampaignIdAsync(campaignId);
            return Ok(notes);
        }

        // GET: api/conceptnote/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var note = await _conceptNoteService.GetByIdAsync(id);
            return Ok(note);
        }

        // POST: api/conceptnote
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConceptNoteCreateDto dto)
        {
            await _conceptNoteService.CreateAsync(dto);
            return Ok(new { message = "Concept note created successfully" });
        }

        // PUT: api/conceptnote/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ConceptNoteUpdateDto dto)
        {
            await _conceptNoteService.UpdateAsync(id, dto);
            return Ok(new { message = "Concept note updated successfully" });
        }

        // DELETE: api/conceptnote/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _conceptNoteService.DeleteAsync(id);
            return Ok(new { message = "Concept note deleted successfully" });
        }
    }
}
