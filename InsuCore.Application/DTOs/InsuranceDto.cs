using InsuCore.Domain.Entities;

namespace InsuCore.Application.DTOs
{
    public class InsuranceDto
    {
        public int Id { get; set; }
        public string? Reference { get; set; }
        public DateTime PolicyIssueDate { get; set; } = DateTime.Now;
        public DateTime? PolicyExpiryDate { get; set; }

        //public int PaymentModeId { get; set; }
        public InsuranceStatus Status { get; set; }
        public int? CreatedById { get; set; }
        public Employee? CreatedBy { get; set; }
        public int InsuranceTypeId { get; set; }
        public InsuranceType? InsuranceType { get; set; }
        public decimal? AmountToPay { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }


        public enum InsuranceStatus
        {
            PendingPayment = 0,
            Active = 1,
            Expired = 2,
            Cancelled = 3,
            Suspended = 4,
            RenewalDeclined = 5,
            SelfClientCreation = 6,
            SelfRegistered = 7
        }
    }
}
