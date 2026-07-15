using InsuCore.Domain.Entities.Insurances.LifeCreditInsurances;

namespace InsuCore.Domain.Entities
{
    public class Lifestyle
    {
        public int Id { get; set; }
        public int LifeCreditInsuranceId { get; set; }
        public LifeCreditInsurance LifeCreditInsurance { get; set; }

        public bool Smokes { get; set; }
        public int? CigarettesPerDay { get; set; }

        public bool DrinksAlcohol { get; set; }
        public string? AlcoholDetails { get; set; }

        public bool PracticesSports { get; set; }
        public string? SportType { get; set; }
    }

}
