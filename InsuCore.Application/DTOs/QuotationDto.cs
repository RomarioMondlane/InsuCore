namespace InsuCore.Application.DTOs
{
    public class QuotationDto
    {
            public int Id { get; set; } 
            public double InsuredCapital { get; set; }
            public int InsuranceTypeId { get; set; } 
            public int DurationInMonths { get; set; }
            public int ClientId { get; set; } 
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public double SimplePremium { get; set; }
            public double PolicyCost { get; set; }
            public double Surcharge { get; set; }
            public double PolicyStampDuty { get; set; }
            public double TotalPremium { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.Now;
        
    }
}
