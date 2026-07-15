using Microsoft.EntityFrameworkCore;

namespace InsuCore.Domain.Entities
{
    [Keyless]
    public class LifeCreditReport
    {
        public DateTime CreationDate { get; set; } 
        public string NAME { get; set; }
        public string? BirthDate { get; set; }
        public int? Age { get; set; }
        public string IdNumber { get; set; }
        public string NUIT { get; set; }
        public double? SumAssured { get; set; }
        public double? BasicPremium { get; set; }
        public double? PolicyCost { get; set; }
        public double? Surcharge { get; set; }
        public double? PolicySeal { get; set; }
        public double? TotalPremium { get; set; }
        public int? PolicyTerm { get; set; }
        public double Adjustment { get; set; }
        public string? STARTDATE { get; set; }      
        public string? TerminationDate { get; set; }

        public string Partner { get; set; }
        public string BranchName { get; set; }
        public DateTime? CloseDate { get; set; } 
        public string Status { get; set; }
    }
}
