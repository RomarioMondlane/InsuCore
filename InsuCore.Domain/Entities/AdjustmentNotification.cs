namespace InsuCore.Domain.Entities
{
    public class AdjustmentNotification
    {
        public int Id { get; set; }
        
        public string ExternalId { get; set; }

         
        public bool IsNotified { get; set; }

         
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
