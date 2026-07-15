using System.ComponentModel.DataAnnotations;

namespace InsuCore.Domain.Entities.Insurances.Quotations
{
    public class Quotation
    {
        public int Id { get; set; }
        
        public  string  ClientName { get; set; }=string.Empty;
        public DateTime? ClientBirthDate { get; set; }
        public double InsuredCapital { get; set; }
        public int InsuranceTypeId { get; set; }
        public InsuranceType InsuranceType { get; set; }
        public int DurationInMonths { get; set; }
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double SimplePremium { get; set; }
        public double PolicyCost { get; set; }
        public double Surcharge { get; set; }
        public double PolicyStampDuty { get; set; }
        public double TotalPremium { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public DateTime GetEndDate() {
            return StartDate.AddMonths(DurationInMonths);
        
        }
    }
}
