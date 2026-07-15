using InsuCore.Domain.Entities.PaymentConfig;
using InsuCore.Shared.Utils;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace InsuCore.Shared.Helpers.Payments.Mpesa
{
    public class MpesaHelper
    {
       
        static string API_KEY = AppSettingsUtil.GetAppSetting("Mpesa:API_KEY");
        static string PUBLIC_KEY = AppSettingsUtil.GetAppSetting("Mpesa:PUBLIC_KEY");

        static string ADDRESS = AppSettingsUtil.GetAppSetting("Mpesa:ADDRESS");
        static string PORT = AppSettingsUtil.GetAppSetting("Mpesa:PORT");
        static string PATH = AppSettingsUtil.GetAppSetting("Mpesa:PATH");
        static string SERVICE_PROVIDER = AppSettingsUtil.GetAppSetting("Mpesa:SERVICE_PROVIDER");


        public static   MpesaApiResponse ProcessTransaction(string phoneNumber, decimal amount
                                                            , string input_ThirdPartyReference1
                                                            , string input_TransactionReference1
                                                            )
        {
            

            // =========================
            // BUILD PAYLOAD (Python add_parameter equivalent)
            // =========================
            var payload = new
            {
                input_TransactionReference = input_TransactionReference1,
                input_CustomerMSISDN = phoneNumber,
                input_Amount = amount,
                input_ThirdPartyReference = input_ThirdPartyReference1,
                input_ServiceProviderCode = SERVICE_PROVIDER
            };

            string jsonPayload = JsonSerializer.Serialize(payload);

            // =========================
            // ENCRYPT API KEY → BEARER TOKEN (JAVA LOGIC)
            // =========================
            string bearerToken = MpesaAuth.GetBearerToken(API_KEY, PUBLIC_KEY);

            // =========================
            // SEND REQUEST
            // =========================
            string url = $"https://{ADDRESS}:{PORT}{PATH}";

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("Origin", "*");
            client.DefaultRequestHeaders.Add("apikey", API_KEY);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {bearerToken}");

            var content = new StringContent(
                jsonPayload,
                Encoding.UTF8,
                "application/json"
            );

            var response = client.PostAsync(url, content).Result;
            var result = response.Content.ReadAsStringAsync().Result;
             
            Console.WriteLine(result);
          return  JsonUtil.DeserializeObject<MpesaApiResponse>(result);
        }
    }

    // =======================================================
    // 🔐 RSA AUTH (EQUIVALENT TO YOUR JAVA CODE)
    // =======================================================
    public static class MpesaAuth
    {
        public static string GetBearerToken(string apiKey, string publicKey)
        {
            using var rsa = RSA.Create();

            rsa.ImportFromPem(FormatPublicKey(publicKey));

            var encrypted = rsa.Encrypt(
                Encoding.UTF8.GetBytes(apiKey),
                RSAEncryptionPadding.Pkcs1
            );

            return Convert.ToBase64String(encrypted);
        }

        private static string FormatPublicKey(string key)
        {
            return $"-----BEGIN PUBLIC KEY-----\n{key}\n-----END PUBLIC KEY-----";
        }
    }
}
