namespace InsuCore.Domain.Entities.PaymentConfig
{
    public class MpesaApiResponse
    {
        public string Output_ResponseCode { get; set; }
        public string Output_ResponseDesc { get; set; }
        public string Output_TransactionID { get; set; }
        public string Output_ConversationID { get; set; }
        public string Output_ThirdPartyReference { get; set; }

    }
}
