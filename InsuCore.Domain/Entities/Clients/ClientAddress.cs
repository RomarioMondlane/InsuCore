namespace InsuCore.Domain.Entities.Clients
{
    public class ClientAddress
    {
        public int Id { get; set; }
        public string? HouseNumber { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
        
    }
}
