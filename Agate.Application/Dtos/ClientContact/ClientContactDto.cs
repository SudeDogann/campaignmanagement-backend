using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Application.Dtos.ClientContact
{
    public class ClientContactDto
    {
        public int ClientContactId { get; set; }

        public int ClientId { get; set; }
        public string ClientName { get; set; }

        public int StaffId { get; set; }
        public string StaffName { get; set; }
    }

}
