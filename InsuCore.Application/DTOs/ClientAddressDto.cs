namespace InsuCore.Application.DTOs
{
    public class ClientAddressDto
    {
        public int Id { get; set; }
        public string? HouseNumber { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public int DistrictId { get; set; } 
    }
}
