namespace Agate.Domain
{
        public class Client
        {
            public int ClientId { get; set; }
            public string Name { get; set; } 
            public string Address { get; set; }
            public string ContactDetails { get; set; }       
            public ICollection<Campaign> Campaigns { get; set; }
            public ICollection<ClientContact> ClientContacts { get; set; }
        }
    
}
