using System.Runtime.InteropServices;

namespace InsuCore.Shared.Utils
{
    public class HttpRequestUtil
    {
        public static HttpResponseMessage HttpGetAction(string baseUrl, string paramter, string url)
        {
            var endpoint = url + paramter;
            var httpClient = RequestConfiguration(baseUrl);
            return httpClient.GetAsync(endpoint).Result;
        }



        public static HttpResponseMessage HttpPostAction(string baseUrl, string body, string path, [Optional] string parameter)
        {
            var endpoint = parameter == null ? path : path + parameter;
            var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
            var client = RequestConfiguration(baseUrl);
            return client.PostAsync(endpoint, content).Result;
        }


        private static HttpClient RequestConfiguration(string baseUrl)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            return new HttpClient(httpClientHandler) { BaseAddress = new Uri(baseUrl) };
        }
    }
}
