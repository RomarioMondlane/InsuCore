namespace InsuCore.Domain.Entities
{
    public class RequestLog
    { 
        public int Id { get; set; }
        
        public string IpAddress { get; set; }

        public string ComputerName { get; set; }

        public string? UserCode { get; set; }
        public string RequestBody { get; set; }
        public string Path { get; set; }

        public string RequestMethod { get; set; }

      
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
