namespace InsuCore.Domain.Entities.PaymentConfig
{
    public class Payment
    {
        public int Id { get; set; }

        public string ExternalId { get; set; }

        // Foreign keys
        public int? PaymentChannelId { get; set; }
        public decimal AmountToPay { get; set; }
        public decimal AmountPaid { get; set; }
        public string? SourceAccount { get; set; }

        // Computed/derived values (optional but useful)
        public decimal OutstandingAmount => AmountToPay - AmountPaid;

        // Payment details
        public string? Reference { get; set; }
        public string? TransactionId { get; set; }
        public string? AuthorizationCode { get; set; }

        // Status tracking
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        // Dates
        public DateTime? PaymentDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
         
        // Navigation properties
        public PaymentChannel? PaymentChannel { get; set; } = null!;
       

        // Optional: linkage to business domain
        public string? Description { get; set; }
        public string? Currency { get; set; } = "MZN";
    }
    public enum PaymentStatus
    {
        Pending,
        PartiallyPaid,
        Paid,
        Failed,
        Cancelled,
        Refunded
    }
}
