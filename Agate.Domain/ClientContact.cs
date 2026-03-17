using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agate.Domain
{
    public class ClientContact
    {
        public int ClientContactId { get; set; }
        public int ClientId { get; set; }
        public int StaffId { get; set; } 
        public Client Client { get; set; }
        public StaffMember StaffMember { get; set; }
    }
}
