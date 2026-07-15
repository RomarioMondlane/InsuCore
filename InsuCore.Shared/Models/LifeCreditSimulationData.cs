namespace InsuCore.Shared.Models
{
    public class LifeCreditSimulationData
    {
        public   string LifeCreditPackage { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime StartDate { get; set; }
        public decimal AssuredCapital { get; set; }
        public int Term { get; set; }
        public LifeCreditToppedUpSimulationData? LifeCreditToppedUpSimulationData { get; set; }

    }

    public class LifeCreditToppedUpSimulationData {
        public DateTime StartDate { get; set; }
        public decimal AssuredCapital { get; set; }
        public decimal OutstandingDebtCapital { get; set; }
        public int Term { get; set; }

    }
}
