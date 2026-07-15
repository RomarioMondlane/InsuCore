namespace InsuCore.Shared.Models
{
    public class PaymentModel
    {
        public int PaymentId { get; set; }
        public int PaymentChannelId { get; set; }
        public string SourceAccount { get; set; }
    }
}
