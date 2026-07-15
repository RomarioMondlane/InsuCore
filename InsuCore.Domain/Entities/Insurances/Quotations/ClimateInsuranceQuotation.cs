namespace InsuCore.Domain.Entities.Insurances.Quotations
{
    public class ClimateInsuranceQuotation
    {
        public int Id { get; set; }

        public string ClientName { get; set; } = string.Empty;
        public DateTime? ClientBirthDate { get; set; }
        public double InsuredCapital { get; set; }
    }
}
