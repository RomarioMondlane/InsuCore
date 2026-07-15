namespace InsuCore.Domain.Entities
{
    public class LifeCreditPackage
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string ShortName { get; set; }
        public int minAge { get; set; }
        public int maxAge { get; set; }
        public int minDuration { get; set; }
        public int maxDuration { get; set; }
        public double MaxCapitalInsured { get; set; }
        public double MinCapitalInsured { get; set; }

        public int InsuranceTypeId { get; set; }
        public InsuranceType InsuranceType { get; set; }    

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
