namespace InsuCore.Domain.Entities
{
    public class DiseaseType
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public bool IsRespiratory { get; set; }

        public bool IsHIVRelated { get; set; }

        public bool IsDisabilityRelated { get; set; }
        public bool IsChronicRelated { get; set; }
    }
}
