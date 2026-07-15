namespace InsuCore.Shared.Models
{
    public class LifeCreditSimulationOutCome
    {
        public decimal AssuredCapital { get; set; }
        public decimal NetPremium { get; set; }          
        public decimal PolicyCost { get; set; }            
        public decimal Surcharge { get; set; }             
        public decimal PolicyStampDuty { get; set; }       
        public decimal TotalPremium { get; set; }          
    }
}
