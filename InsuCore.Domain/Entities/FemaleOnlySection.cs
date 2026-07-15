using InsuCore.Domain.Entities.Insurances.LifeCreditInsurances;

namespace InsuCore.Domain.Entities
{
    public class FemaleOnlySection
    {
        public int Id { get; set; }
        public int LifeCreditInsuranceId { get; set; }
        public LifeCreditInsurance LifeCreditInsurance { get; set; }

        public bool IsPregnant { get; set; }
        public int? MonthsPregnant { get; set; }

        public bool WasPregnant { get; set; }
        public string? PregnancyOutcome { get; set; }

        public bool HadAbortionOrPrematureBirth { get; set; }
        public int? AbortionOrPrematureMonths { get; set; }
        public string? PregnancyDetails { get; set; }
    }

}
