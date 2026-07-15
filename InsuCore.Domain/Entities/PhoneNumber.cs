using InsuCore.Domain.Entities.Clients;

namespace InsuCore.Domain.Entities
{
    public class PhoneNumber
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public Client Client { get; set; }
        public int ClientId { get; set; }
    }
}
