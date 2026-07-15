namespace InsuCore.Domain.Entities.PaymentConfig
{
    public class MpesaSettings
    {
        public string ApiKey { get; set; }
        public string PublicKey { get; set; }
        public string Address { get; set; }
        public int Port { get; set; }
        public string Path { get; set; }
        public string Reference { get; set; }
        public string ThirdPartyReference { get; set; }
        public string ServiceProviderCode { get; set; }
    }
}
