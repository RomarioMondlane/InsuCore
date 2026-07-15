using InsuCore.Domain.Entities.Insurances.LifeCreditInsurances;

namespace InsuCore.Domain.Entities
{
    public class PersonalHistory
    {
        public int Id { get; set; }
        public int LifeCreditInsuranceId { get; set; }
        public LifeCreditInsurance LifeCreditInsurance { get; set; }

        public bool HadSurgery { get; set; }
        public string? SurgeryDetails { get; set; }

        public bool HasDiabetes { get; set; }
        public bool HasBloodPressure { get; set; }
        public string? BloodPressureContract { get; set; }
        public string? BloodPressureRelaxed { get; set; }

        public bool HasCancer { get; set; }
        public bool HasAnemia { get; set; }

        public bool HasHIV { get; set; }
        public bool OnART { get; set; }
        public bool HasHIVOpportunisticDiseases { get; set; }
        public bool HasChronicIllness { get; set; }
        
        //public string? OpportunisticDiseases { get; set; }

        public bool HasRespiratoryDiseases { get; set; }
        //public string? RespiratoryDetails { get; set; }
        

        public bool HasDisability { get; set; }
        public string? DisabilityDetails { get; set; }
    }

}
