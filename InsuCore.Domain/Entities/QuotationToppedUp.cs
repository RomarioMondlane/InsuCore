using InsuCore.Domain.Entities.Quotations;

namespace InsuCore.Domain.Entities
{
    public class QuotationToppedUp
    {
        public int Id { get; set; }
        public double InsuredCapitalToppedUp { get; set; }
        public int DurationInMonthsToppedUp { get; set; }
        public DateTime StartDateToppedUp { get; set; }
        public DateTime EndDateToppedUp { get; set; }
        public double OutstandingDebtCapital { get;set; }
        public double SimplePremiumToppedUp { get; set; }
        public double PolicyCostToppedUp { get; set; }
        public double SurchargeToppedUp { get; set; }
        public double PolicyStampDutyToppedUp { get; set; }
        public double TotalPremiumToppedUp { get; set; }
        public int QuotationId { get; set; }
        public Quotation Quotation { get; set; }

    }
}
