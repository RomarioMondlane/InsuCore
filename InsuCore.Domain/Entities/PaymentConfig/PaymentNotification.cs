namespace InsuCore.Domain.Entities.PaymentConfig
{
    public class PaymentNotification
    {
        public int Id { get; set; }

        // Foreign key
        public int PaymentId { get; set; }

        // Navigation property
        public virtual Payment Payment { get; set; } 

        // Better naming + constraints
        public string NotificationGroup { get; set; }

        // Auditing
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

         
        public bool IsNotified { get; set; }  
    }
}
