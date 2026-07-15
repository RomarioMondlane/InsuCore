using InsuCore.Domain.Entities.PaymentConfig;

namespace InsuCore.Shared.Helpers.Payments.Mpesa
{
    public class MpesaResponseHelper
    {


        public static void HandleMpesaResponse(MpesaApiResponse response)
        {
            switch (response.Output_ResponseCode)
            {
                case "INS-0":
                    return;

                case "INS-10":
                    throw new InvalidOperationException("Transação duplicada.");

                case "INS-6":
                    throw new InvalidOperationException("Transação falhada.");

                case "INS-5":
                    throw new InvalidOperationException("Transação cancelada pelo cliente.");

                case "INS-9":
                    throw new InvalidOperationException("Tempo de solicitação excedido.");

                case "INS-2006":
                    throw new InvalidOperationException("Cliente com saldo insuficiente.");

                default:
                    throw new InvalidOperationException(
                        $"Erro Mpesa: {response.Output_ResponseDesc}");
            }
        }
    }
}
