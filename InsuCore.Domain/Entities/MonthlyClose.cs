namespace InsuCore.Domain.Entities
{
    public class MonthlyClose
    {
        public int Id { get; set; }

        // Reference to the partner
        public int PartnerId { get; set; }
        public virtual Partner Partner { get; set; }

        // Reference to the insurance type
        public int InsuranceTypeId { get; set; }
        public virtual InsuranceType InsuranceType { get; set; }

        // The month and year of the closure
        public int Month { get; set; }
        public int Year { get; set; }

        // Date when the close was actually performed
        public DateTime CloseDate { get; set; }

        // User who performed the close
        public string? ClosedBy { get; set; }

        // Status of the close (e.g., Pending, Completed)
        public string? Status { get; set; }

        // Optional notes or comments
        public string? Remarks { get; set; }

        // Total transactions processed in this month
        public double TotalAmount { get; set; }

        // Optional: flag if adjustments were made after close
        public bool HasAdjustments { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
