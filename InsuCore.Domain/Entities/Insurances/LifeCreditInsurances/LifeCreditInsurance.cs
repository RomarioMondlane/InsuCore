using InsuCore.Domain.Entities.Clients;

namespace InsuCore.Domain.Entities.Insurances.LifeCreditInsurances
{
    public class LifeCreditInsurance
    {
        public int Id { get; set; }
        public double InsuredCapital { get; set; }
        public int DurationInMonths { get; set; }
        public string Beneficiary { get; set; }
        public string PolicyHolder { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? PolicyNumber { get; set; }
        public double SimplePremium { get; set; }
        public double PolicyCost { get; set; }
        public double Surcharge { get; set; }
        public double PolicyStampDuty { get; set; }
        public double TotalPremium { get; set; }
        public double Adjustment { get; set; }
        public string? CertificateNumber { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int CreatorBranchId { get; set; }
        public Branch CreatorBranch { get; set; }
        public int CreatorId { get; set; }
        public Employee Creator { get; set; }
        public int? ModifiedById { get; set; }
        public Employee? ModifiedBy { get; set; }
        public int CreditLifePackageId { get; set; }
        public LifeCreditPackage CreditLifePackage { get; set; }
        public PaymentFrequency PaymentFrequency { get; set; } = PaymentFrequency.Unico;
        public Lifestyle Lifestyle { get; set; }
        public FamilyHistory FamilyHistory { get; set; }
        public PersonalHistory PersonalHistory { get; set; }
        public FemaleOnlySection? FemaleOnly { get; set; }
        public List<DigitalSignature> DigitalSignatures { get; set; }
        public List<ClientDiseaseType>? ClientDiseaseTypes { get; set;}
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

    }
    public enum PaymentFrequency
    {
        Trimestral,
        Semestral,
        Anual,
        Unico
    }
}
