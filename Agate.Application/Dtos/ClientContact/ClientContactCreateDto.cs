using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.ClientContact
{
    public class ClientContactCreateDto
    {
        public int ClientId { get; set; }
        public int StaffId { get; set; }
    }
}
