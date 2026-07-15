namespace InsuCore.Domain.Entities.Clients
{
    public class ClientPhysicalMeasurement
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public double Height { get; set; }
        public double Weight { get; set; }

     
    }
}
