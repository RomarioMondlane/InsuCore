using InsuCore.Application.DTOs;
using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Repositories.Employees;
using InsuCore.Shared.Models;
using InsuCore.Shared.Utils;

namespace InsuCore.Application.Services
{
    public class AuditorAware
    {

        private static string _authApiUrl = AppSettingsUtil.GetAppSetting("AuthApi");
        private EmployeeRepository _employeeRepository;

        public AuditorAware()
        {
            _employeeRepository = new EmployeeRepository();
        }

        public Employee Audit(string token)
        {
            var fixToken = token.Replace("Bearer", "").Trim();
            var tokenStatusBody = new TokenStatusBody { token = fixToken };
            var response = HttpRequestUtil.HttpPostAction(_authApiUrl, JsonUtil.Serialize(tokenStatusBody), "Auth/user");
            var parsedResponse = JsonUtil.DeserializeObject<ApiResponse<SecureBridgeEmployee>>(response.Content.ReadAsStringAsync().Result);
            if (parsedResponse.Data != null)
            {
                return _employeeRepository.GetEmployee(parsedResponse.Data.UserCode);
            }
            return null;
        }
        public async Task<IsAuthenticatedModel> IsAuthenticated(string token)
        {

            var tokenStatusBody = new TokenStatusBody { token = token };
            var response = HttpRequestUtil.HttpPostAction(
                _authApiUrl,
                JsonUtil.Serialize(tokenStatusBody),
                "Auth/tokenStatus"
            );
            bool IsAuth = false;
            var content = await response.Content.ReadAsStringAsync();
            var parsedResponse = JsonUtil.DeserializeObject<ApiResponse<TokenStatusResponse>>(content);

            if (parsedResponse?.Success != true)
            {
                throw new Exception("Erro ao validar o token.");

            }

            var tStatus = parsedResponse.Data;
            switch (tStatus.Status)
            {
                case 101:
                    tStatus.Message = "Falha na autenticação";
                    IsAuth = false; break;
                case 102:
                    tStatus.Message = "Sessão expirada";
                    IsAuth = false; break;
                case 103:
                    IsAuth = false; break;
                case 100:
                default:
                    IsAuth = true;
                    break;
            }
            var userDetailsResponse = HttpRequestUtil.HttpPostAction(
             _authApiUrl,
             JsonUtil.Serialize(tokenStatusBody),
                "Auth/user");
            var userDetailsParsedResponse = JsonUtil.DeserializeObject<ApiResponse<EmployeeDto>>(content);

            var isAuthenticatedModel = new IsAuthenticatedModel
            {
                isAuth = IsAuth,
                userCode = userDetailsParsedResponse.Data.ExternalId
            };

            return isAuthenticatedModel;
        }

    }
}
