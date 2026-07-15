using InsuCore.Domain.Entities.PaymentConfig;

namespace InsuCore.Domain.Entities.Insurances
{
    public class Insurance
    {
        public int Id { get; set; }
        public string Reference { get; set; }
        public string ExternalId { get; set; } 
        public DateTime PolicyIssueDate { get; set; } = DateTime.Now;
        public DateTime? PolicyExpiryDate { get; set; }

        public int? PaymentModeId { get; set; }
        public PaymentMode? PaymentMode { get; set; }

        public int? CreatedById { get; set; }
        public Employee? CreatedBy { get; set; }
        public int InsuranceTypeId { get; set; }
        public InsuranceType InsuranceType { get; set; }
        public decimal AmountToPay { get; set; }
        
        public InsuranceStatus Status { get; set; }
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
            SelfClientCreation = 6 
        }
        public static string GenerateCode()
        {
            string prefix = "SA";
            string datePart = DateTime.UtcNow.ToString("yyyyMMdd");

            string randomPart = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("=", "")
                .Replace("+", "")
                .Replace("/", "")
                .Substring(0, 6)
                .ToUpper();

            return $"{prefix}{datePart}{randomPart}";
        }
    }
}
