using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.ConceptNote;

namespace Agate.Application.Interfaces
{
    public interface IConceptNoteService
    {
        Task<List<ConceptNoteDto>> GetByCampaignIdAsync(int campaignId);
        Task<ConceptNoteDto> GetByIdAsync(int id);
        Task CreateAsync(ConceptNoteCreateDto dto);
        Task UpdateAsync(int id, ConceptNoteUpdateDto dto);
        Task DeleteAsync(int id);
    }

}

