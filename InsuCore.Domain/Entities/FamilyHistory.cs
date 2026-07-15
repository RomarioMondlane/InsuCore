using InsuCore.Domain.Entities.Insurances.LifeCreditInsurances;

namespace InsuCore.Domain.Entities
{
    public class FamilyHistory
    {
        public int Id { get; set; }
        public int LifeCreditInsuranceId { get; set; }
        public LifeCreditInsurance LifeCreditInsurance { get; set; }

        public bool HasDiabetes { get; set; }
        public bool HasHeartDisease { get; set; }
        public bool HasHypertension { get; set; }
        public bool HasCancer { get; set; }
        public bool HasHereditaryDisease { get; set; }

        public string? DegreeOfKinship { get; set; }
    }

}
