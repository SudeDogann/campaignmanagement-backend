using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agate.Application.Dtos.ClientContact;

namespace Agate.Application.Interfaces
{
    public interface IClientContactService
    {
        Task<ClientContactDto> AssignContactAsync(ClientContactCreateDto dto);
        Task<bool> RemoveContactAsync(int clientContactId);
        Task<List<ClientContactDto>> GetByClientIdAsync(int clientId);
    }

}
