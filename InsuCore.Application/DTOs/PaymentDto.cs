using InsuCore.Domain.Entities.PaymentConfig;

namespace InsuCore.Application.DTOs
{
    public class PaymentDto
    {
        public int Id { get; set; } 
        public decimal AmountToPay { get; set; }
        public decimal AmountPaid { get; set; }
        public int? PaymentChannelId { get; set; }
        public decimal OutstandingAmount => AmountToPay - AmountPaid;
        public string? SourceAccount { get; set; }
        public string? Reference { get; set; }
        public string? TransactionId { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? Currency { get; set; } = "MZN";
    }
}
