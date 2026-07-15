using InsuCore.Shared.Models;

namespace InsuCore.Shared.Utils
{
    public class EmployeeSignatureUtil
    {
        private static string _authApiUrl = AppSettingsUtil.GetAppSetting("AuthApi");


        public static byte[] getEmployeeSignature(string userCode)
        {

            var response = HttpRequestUtil.HttpGetAction(_authApiUrl, $"?userCode={userCode}", "Employee/signature");

            var parsedResponse = JsonUtil.DeserializeObject<ApiResponse<SecureBridgeEmployee>>(response.Content.ReadAsStringAsync().Result);

            if (parsedResponse?.Success == true)
            {
                return parsedResponse.Data.Signature;
                //AuthEmployee
            }
            return null;

        }
    }
}
