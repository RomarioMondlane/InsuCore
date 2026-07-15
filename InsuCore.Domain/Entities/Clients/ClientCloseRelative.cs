namespace InsuCore.Domain.Entities.Clients
{
    public class ClientCloseRelative
    {

        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public int RelationshipDegreeId { get; set; }
        public RelationshipDegree RelationshipDegree { get; set; }
    }
}
